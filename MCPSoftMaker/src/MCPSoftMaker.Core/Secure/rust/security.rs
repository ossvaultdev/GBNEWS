//! The homemade security library for Rust programs written by MCPSoftMaker, with no outside crate.
//! It holds Keccak (SHA-3 and SHAKE), SHA-256, HKDF, the post-quantum key exchange ML-KEM-768 (FIPS 203),
//! ChaCha20-Poly1305 (RFC 8439) and a secure TCP channel that keys itself with ML-KEM. The cryptography is
//! homemade for this product: audit it before a high-stakes use.

// ============================================================ Keccak: SHA-3 and SHAKE

pub mod keccak {
    const ROUND_CONSTANTS: [u64; 24] = [
        0x0000000000000001, 0x0000000000008082, 0x800000000000808a, 0x8000000080008000,
        0x000000000000808b, 0x0000000080000001, 0x8000000080008081, 0x8000000000008009,
        0x000000000000008a, 0x0000000000000088, 0x0000000080008009, 0x000000008000000a,
        0x000000008000808b, 0x800000000000008b, 0x8000000000008089, 0x8000000000008003,
        0x8000000000008002, 0x8000000000000080, 0x000000000000800a, 0x800000008000000a,
        0x8000000080008081, 0x8000000000008080, 0x0000000080000001, 0x8000000080008008,
    ];
    const ROTATION: [u32; 25] = [
        0, 1, 62, 28, 27, 36, 44, 6, 55, 20, 3, 10, 43, 25, 39, 41, 45, 15, 21, 8, 18, 2, 61, 56, 14,
    ];

    fn permute(state: &mut [u64; 25]) {
        for round in 0..24 {
            let mut c = [0u64; 5];
            for x in 0..5 {
                c[x] = state[x] ^ state[x + 5] ^ state[x + 10] ^ state[x + 15] ^ state[x + 20];
            }
            let mut d = [0u64; 5];
            for x in 0..5 {
                d[x] = c[(x + 4) % 5] ^ c[(x + 1) % 5].rotate_left(1);
            }
            for x in 0..5 {
                for y in 0..5 {
                    state[x + 5 * y] ^= d[x];
                }
            }
            let mut b = [0u64; 25];
            for x in 0..5 {
                for y in 0..5 {
                    b[y + 5 * ((2 * x + 3 * y) % 5)] = state[x + 5 * y].rotate_left(ROTATION[x + 5 * y]);
                }
            }
            for x in 0..5 {
                for y in 0..5 {
                    state[x + 5 * y] = b[x + 5 * y] ^ ((!b[(x + 1) % 5 + 5 * y]) & b[(x + 2) % 5 + 5 * y]);
                }
            }
            state[0] ^= ROUND_CONSTANTS[round];
        }
    }

    fn sponge(message: &[u8], rate: usize, domain: u8, output_len: usize) -> Vec<u8> {
        let mut state = [0u64; 25];
        let mut offset = 0;
        while message.len() - offset >= rate {
            absorb(&mut state, &message[offset..offset + rate]);
            permute(&mut state);
            offset += rate;
        }
        let mut block = vec![0u8; rate];
        let remaining = message.len() - offset;
        block[..remaining].copy_from_slice(&message[offset..]);
        block[remaining] ^= domain;
        block[rate - 1] ^= 0x80;
        absorb(&mut state, &block);
        permute(&mut state);

        let mut output = vec![0u8; output_len];
        let mut produced = 0;
        loop {
            let take = core::cmp::min(rate, output_len - produced);
            for i in 0..take {
                output[produced + i] = (state[i / 8] >> (8 * (i % 8))) as u8;
            }
            produced += take;
            if produced >= output_len {
                break;
            }
            permute(&mut state);
        }
        output
    }

    fn absorb(state: &mut [u64; 25], data: &[u8]) {
        for (i, &byte) in data.iter().enumerate() {
            state[i / 8] ^= (byte as u64) << (8 * (i % 8));
        }
    }

    pub fn sha3_256(message: &[u8]) -> [u8; 32] {
        let mut out = [0u8; 32];
        out.copy_from_slice(&sponge(message, 136, 0x06, 32));
        out
    }

    pub fn sha3_512(message: &[u8]) -> [u8; 64] {
        let mut out = [0u8; 64];
        out.copy_from_slice(&sponge(message, 72, 0x06, 64));
        out
    }

    pub fn shake128(message: &[u8], output_len: usize) -> Vec<u8> {
        sponge(message, 168, 0x1f, output_len)
    }

    pub fn shake256(message: &[u8], output_len: usize) -> Vec<u8> {
        sponge(message, 136, 0x1f, output_len)
    }

    /// A SHAKE-128 reader that gives bytes block by block, for the rejection sampling of ML-KEM.
    pub struct Shake128Reader {
        state: [u64; 25],
        buffer: [u8; 168],
        position: usize,
    }

    impl Shake128Reader {
        pub fn new(seed: &[u8]) -> Self {
            let mut state = [0u64; 25];
            let mut block = [0u8; 168];
            block[..seed.len()].copy_from_slice(seed);
            block[seed.len()] ^= 0x1f;
            block[167] ^= 0x80;
            for i in 0..168 {
                state[i / 8] ^= (block[i] as u64) << (8 * (i % 8));
            }
            permute(&mut state);
            let mut reader = Shake128Reader { state, buffer: [0u8; 168], position: 0 };
            reader.fill();
            reader
        }

        fn fill(&mut self) {
            for i in 0..168 {
                self.buffer[i] = (self.state[i / 8] >> (8 * (i % 8))) as u8;
            }
            self.position = 0;
        }

        pub fn read(&mut self, destination: &mut [u8]) {
            let mut written = 0;
            while written < destination.len() {
                if self.position == 168 {
                    permute(&mut self.state);
                    self.fill();
                }
                let take = core::cmp::min(destination.len() - written, 168 - self.position);
                destination[written..written + take]
                    .copy_from_slice(&self.buffer[self.position..self.position + take]);
                self.position += take;
                written += take;
            }
        }
    }
}

// ============================================================ SHA-256, HMAC and HKDF

pub mod hash {
    const K: [u32; 64] = [
        0x428a2f98, 0x71374491, 0xb5c0fbcf, 0xe9b5dba5, 0x3956c25b, 0x59f111f1, 0x923f82a4, 0xab1c5ed5,
        0xd807aa98, 0x12835b01, 0x243185be, 0x550c7dc3, 0x72be5d74, 0x80deb1fe, 0x9bdc06a7, 0xc19bf174,
        0xe49b69c1, 0xefbe4786, 0x0fc19dc6, 0x240ca1cc, 0x2de92c6f, 0x4a7484aa, 0x5cb0a9dc, 0x76f988da,
        0x983e5152, 0xa831c66d, 0xb00327c8, 0xbf597fc7, 0xc6e00bf3, 0xd5a79147, 0x06ca6351, 0x14292967,
        0x27b70a85, 0x2e1b2138, 0x4d2c6dfc, 0x53380d13, 0x650a7354, 0x766a0abb, 0x81c2c92e, 0x92722c85,
        0xa2bfe8a1, 0xa81a664b, 0xc24b8b70, 0xc76c51a3, 0xd192e819, 0xd6990624, 0xf40e3585, 0x106aa070,
        0x19a4c116, 0x1e376c08, 0x2748774c, 0x34b0bcb5, 0x391c0cb3, 0x4ed8aa4a, 0x5b9cca4f, 0x682e6ff3,
        0x748f82ee, 0x78a5636f, 0x84c87814, 0x8cc70208, 0x90befffa, 0xa4506ceb, 0xbef9a3f7, 0xc67178f2,
    ];

    pub fn sha256(message: &[u8]) -> [u8; 32] {
        let mut h: [u32; 8] = [
            0x6a09e667, 0xbb67ae85, 0x3c6ef372, 0xa54ff53a, 0x510e527f, 0x9b05688c, 0x1f83d9ab, 0x5be0cd19,
        ];
        let bit_length = (message.len() as u64) * 8;
        let mut padded = message.to_vec();
        padded.push(0x80);
        while padded.len() % 64 != 56 {
            padded.push(0);
        }
        padded.extend_from_slice(&bit_length.to_be_bytes());

        for chunk in padded.chunks_exact(64) {
            let mut w = [0u32; 64];
            for i in 0..16 {
                w[i] = u32::from_be_bytes([chunk[4 * i], chunk[4 * i + 1], chunk[4 * i + 2], chunk[4 * i + 3]]);
            }
            for i in 16..64 {
                let s0 = w[i - 15].rotate_right(7) ^ w[i - 15].rotate_right(18) ^ (w[i - 15] >> 3);
                let s1 = w[i - 2].rotate_right(17) ^ w[i - 2].rotate_right(19) ^ (w[i - 2] >> 10);
                w[i] = w[i - 16].wrapping_add(s0).wrapping_add(w[i - 7]).wrapping_add(s1);
            }
            let (mut a, mut b, mut c, mut d, mut e, mut f, mut g, mut hh) =
                (h[0], h[1], h[2], h[3], h[4], h[5], h[6], h[7]);
            for i in 0..64 {
                let s1 = e.rotate_right(6) ^ e.rotate_right(11) ^ e.rotate_right(25);
                let ch = (e & f) ^ ((!e) & g);
                let t1 = hh.wrapping_add(s1).wrapping_add(ch).wrapping_add(K[i]).wrapping_add(w[i]);
                let s0 = a.rotate_right(2) ^ a.rotate_right(13) ^ a.rotate_right(22);
                let maj = (a & b) ^ (a & c) ^ (b & c);
                let t2 = s0.wrapping_add(maj);
                hh = g; g = f; f = e; e = d.wrapping_add(t1); d = c; c = b; b = a; a = t1.wrapping_add(t2);
            }
            h[0] = h[0].wrapping_add(a); h[1] = h[1].wrapping_add(b); h[2] = h[2].wrapping_add(c);
            h[3] = h[3].wrapping_add(d); h[4] = h[4].wrapping_add(e); h[5] = h[5].wrapping_add(f);
            h[6] = h[6].wrapping_add(g); h[7] = h[7].wrapping_add(hh);
        }

        let mut out = [0u8; 32];
        for i in 0..8 {
            out[4 * i..4 * i + 4].copy_from_slice(&h[i].to_be_bytes());
        }
        out
    }

    pub fn hmac_sha256(key: &[u8], message: &[u8]) -> [u8; 32] {
        let mut block = [0u8; 64];
        if key.len() > 64 {
            block[..32].copy_from_slice(&sha256(key));
        } else {
            block[..key.len()].copy_from_slice(key);
        }
        let mut inner = [0u8; 64];
        let mut outer = [0u8; 64];
        for i in 0..64 {
            inner[i] = block[i] ^ 0x36;
            outer[i] = block[i] ^ 0x5c;
        }
        let mut inner_data = inner.to_vec();
        inner_data.extend_from_slice(message);
        let inner_hash = sha256(&inner_data);
        let mut outer_data = outer.to_vec();
        outer_data.extend_from_slice(&inner_hash);
        sha256(&outer_data)
    }

    /// HKDF-SHA-256, enough for one 32-byte key.
    pub fn hkdf_sha256(secret: &[u8], info: &[u8]) -> [u8; 32] {
        let salt = [0u8; 32];
        let prk = hmac_sha256(&salt, secret);
        let mut data = info.to_vec();
        data.push(1);
        hmac_sha256(&prk, &data)
    }
}

// ============================================================ ML-KEM-768 (FIPS 203)

pub mod mlkem {
    use super::keccak;
    use std::sync::OnceLock;

    const N: usize = 256;
    const Q: i32 = 3329;
    const K: usize = 3;
    const ETA1: usize = 2;
    const ETA2: usize = 2;
    const DU: usize = 10;
    const DV: usize = 4;

    pub const PUBLIC_KEY_SIZE: usize = 384 * K + 32;
    pub const PRIVATE_KEY_SIZE: usize = 768 * K + 96;
    pub const CIPHERTEXT_SIZE: usize = 32 * (DU * K + DV);
    pub const SHARED_SECRET_SIZE: usize = 32;

    fn bit_reverse7(value: usize) -> usize {
        let mut reversed = 0;
        for i in 0..7 {
            reversed |= ((value >> i) & 1) << (6 - i);
        }
        reversed
    }

    fn power(base: i32, mut exponent: usize) -> i32 {
        let mut result: i64 = 1;
        let mut b = base as i64;
        while exponent > 0 {
            if exponent & 1 == 1 {
                result = result * b % Q as i64;
            }
            b = b * b % Q as i64;
            exponent >>= 1;
        }
        result as i32
    }

    fn zetas() -> &'static [i32; 128] {
        static TABLE: OnceLock<[i32; 128]> = OnceLock::new();
        TABLE.get_or_init(|| {
            let mut z = [0i32; 128];
            for i in 0..128 {
                z[i] = power(17, bit_reverse7(i));
            }
            z
        })
    }

    fn pair_zetas() -> &'static [i32; 128] {
        static TABLE: OnceLock<[i32; 128]> = OnceLock::new();
        TABLE.get_or_init(|| {
            let mut z = [0i32; 128];
            for i in 0..128 {
                z[i] = power(17, 2 * bit_reverse7(i) + 1);
            }
            z
        })
    }

    fn reduce(value: i32) -> i32 {
        ((value % Q) + Q) % Q
    }

    fn ntt(f: &mut [i32; N]) {
        let z = zetas();
        let mut index = 1;
        let mut len = 128;
        while len >= 2 {
            let mut start = 0;
            while start < N {
                let zeta = z[index];
                index += 1;
                for j in start..start + len {
                    let t = (zeta as i64 * f[j + len] as i64 % Q as i64) as i32;
                    f[j + len] = reduce(f[j] - t);
                    f[j] = reduce(f[j] + t);
                }
                start += 2 * len;
            }
            len >>= 1;
        }
    }

    fn inverse_ntt(f: &mut [i32; N]) {
        let z = zetas();
        let mut index: i32 = 127;
        let mut len = 2;
        while len <= 128 {
            let mut start = 0;
            while start < N {
                let zeta = z[index as usize];
                index -= 1;
                for j in start..start + len {
                    let t = f[j];
                    f[j] = reduce(t + f[j + len]);
                    f[j + len] = (zeta as i64 * reduce(f[j + len] - t) as i64 % Q as i64) as i32;
                }
                start += 2 * len;
            }
            len <<= 1;
        }
        for i in 0..N {
            f[i] = (f[i] as i64 * 3303 % Q as i64) as i32;
        }
    }

    fn multiply_ntt(a: &[i32; N], b: &[i32; N]) -> [i32; N] {
        let g = pair_zetas();
        let mut c = [0i32; N];
        for i in 0..128 {
            let (a0, a1, b0, b1, gamma) = (a[2 * i] as i64, a[2 * i + 1] as i64, b[2 * i] as i64, b[2 * i + 1] as i64, g[i] as i64);
            c[2 * i] = ((a0 * b0 + a1 * b1 % Q as i64 * gamma) % Q as i64) as i32;
            c[2 * i + 1] = ((a0 * b1 + a1 * b0) % Q as i64) as i32;
        }
        c
    }

    fn add(into: &mut [i32; N], other: &[i32; N]) {
        for i in 0..N {
            into[i] = reduce(into[i] + other[i]);
        }
    }

    fn sample_ntt(seed: &[u8]) -> [i32; N] {
        let mut reader = keccak::Shake128Reader::new(seed);
        let mut f = [0i32; N];
        let mut three = [0u8; 3];
        let mut count = 0;
        while count < N {
            reader.read(&mut three);
            let d1 = three[0] as i32 | (((three[1] & 0x0f) as i32) << 8);
            let d2 = (three[1] >> 4) as i32 | ((three[2] as i32) << 4);
            if d1 < Q && count < N {
                f[count] = d1;
                count += 1;
            }
            if d2 < Q && count < N {
                f[count] = d2;
                count += 1;
            }
        }
        f
    }

    fn sample_cbd(seed: &[u8], counter: u8, eta: usize) -> [i32; N] {
        let mut input = seed.to_vec();
        input.push(counter);
        let bytes = keccak::shake256(&input, 64 * eta);
        let mut f = [0i32; N];
        let mut bit = 0;
        let read_bit = |bytes: &[u8], position: usize| -> i32 { ((bytes[position >> 3] >> (position & 7)) & 1) as i32 };
        for i in 0..N {
            let mut x = 0;
            let mut y = 0;
            for _ in 0..eta {
                x += read_bit(&bytes, bit);
                bit += 1;
            }
            for _ in 0..eta {
                y += read_bit(&bytes, bit);
                bit += 1;
            }
            f[i] = reduce(x - y);
        }
        f
    }

    fn compress(x: i32, d: usize) -> i32 {
        ((x as i64 * (1i64 << (d + 1)) + Q as i64) / (2 * Q as i64)) as i32 & ((1 << d) - 1)
    }

    fn decompress(y: i32, d: usize) -> i32 {
        ((y as i64 * (2 * Q as i64) + (1i64 << d)) / (1i64 << (d + 1))) as i32
    }

    fn byte_encode(vector: &[[i32; N]], d: usize) -> Vec<u8> {
        let mut output = vec![0u8; vector.len() * 32 * d];
        let mut bit = 0;
        for poly in vector {
            for &coefficient in poly.iter() {
                for i in 0..d {
                    if (coefficient >> i) & 1 == 1 {
                        output[bit >> 3] |= 1 << (bit & 7);
                    }
                    bit += 1;
                }
            }
        }
        output
    }

    fn byte_decode(bytes: &[u8], count: usize, d: usize) -> Vec<[i32; N]> {
        let mask = if d == 12 { 0xfff } else { (1 << d) - 1 };
        let modulus = if d == 12 { Q } else { 1 << d };
        let mut vector = Vec::with_capacity(count);
        let mut bit = 0;
        for _ in 0..count {
            let mut poly = [0i32; N];
            for i in 0..N {
                let mut value = 0i32;
                for j in 0..d {
                    value |= (((bytes[bit >> 3] >> (bit & 7)) & 1) as i32) << j;
                    bit += 1;
                }
                poly[i] = (value & mask) % modulus;
            }
            vector.push(poly);
        }
        vector
    }

    fn compress_vector(vector: &[[i32; N]], d: usize) -> Vec<[i32; N]> {
        vector.iter().map(|poly| {
            let mut out = [0i32; N];
            for i in 0..N {
                out[i] = compress(poly[i], d);
            }
            out
        }).collect()
    }

    fn decompress_vector(vector: &[[i32; N]], d: usize) -> Vec<[i32; N]> {
        vector.iter().map(|poly| {
            let mut out = [0i32; N];
            for i in 0..N {
                out[i] = decompress(poly[i], d);
            }
            out
        }).collect()
    }

    fn build_matrix(rho: &[u8]) -> Vec<Vec<[i32; N]>> {
        let mut matrix = Vec::with_capacity(K);
        for i in 0..K {
            let mut row = Vec::with_capacity(K);
            for j in 0..K {
                let mut seed = [0u8; 34];
                seed[..32].copy_from_slice(rho);
                seed[32] = j as u8;
                seed[33] = i as u8;
                row.push(sample_ntt(&seed));
            }
            matrix.push(row);
        }
        matrix
    }

    fn decode_message(message: &[u8]) -> [i32; N] {
        let mut mu = [0i32; N];
        for i in 0..N {
            mu[i] = decompress(((message[i >> 3] >> (i & 7)) & 1) as i32, 1);
        }
        mu
    }

    fn encode_message(w: &[i32; N]) -> [u8; 32] {
        let mut message = [0u8; 32];
        for i in 0..N {
            if compress(w[i], 1) == 1 {
                message[i >> 3] |= 1 << (i & 7);
            }
        }
        message
    }

    fn pke_keygen(seed: &[u8]) -> (Vec<u8>, Vec<u8>) {
        let mut expanded = seed.to_vec();
        expanded.push(K as u8);
        let g = keccak::sha3_512(&expanded);
        let rho = &g[..32];
        let sigma = &g[32..];
        let matrix = build_matrix(rho);

        let mut counter = 0u8;
        let mut s: Vec<[i32; N]> = Vec::with_capacity(K);
        let mut e: Vec<[i32; N]> = Vec::with_capacity(K);
        for _ in 0..K {
            s.push(sample_cbd(sigma, counter, ETA1));
            counter += 1;
        }
        for _ in 0..K {
            e.push(sample_cbd(sigma, counter, ETA1));
            counter += 1;
        }
        for poly in s.iter_mut() {
            ntt(poly);
        }
        for poly in e.iter_mut() {
            ntt(poly);
        }

        let mut t: Vec<[i32; N]> = Vec::with_capacity(K);
        for i in 0..K {
            let mut sum = [0i32; N];
            for j in 0..K {
                add(&mut sum, &multiply_ntt(&matrix[i][j], &s[j]));
            }
            add(&mut sum, &e[i]);
            t.push(sum);
        }

        let mut encryption_key = byte_encode(&t, 12);
        encryption_key.extend_from_slice(rho);
        let decryption_key = byte_encode(&s, 12);
        (encryption_key, decryption_key)
    }

    fn pke_encrypt(encryption_key: &[u8], message: &[u8], randomness: &[u8]) -> Vec<u8> {
        let t = byte_decode(&encryption_key[..384 * K], K, 12);
        let rho = &encryption_key[384 * K..];
        let matrix = build_matrix(rho);

        let mut counter = 0u8;
        let mut y: Vec<[i32; N]> = Vec::with_capacity(K);
        let mut e1: Vec<[i32; N]> = Vec::with_capacity(K);
        for _ in 0..K {
            y.push(sample_cbd(randomness, counter, ETA1));
            counter += 1;
        }
        for _ in 0..K {
            e1.push(sample_cbd(randomness, counter, ETA2));
            counter += 1;
        }
        let e2 = sample_cbd(randomness, counter, ETA2);
        for poly in y.iter_mut() {
            ntt(poly);
        }

        let mut u: Vec<[i32; N]> = Vec::with_capacity(K);
        for i in 0..K {
            let mut sum = [0i32; N];
            for j in 0..K {
                add(&mut sum, &multiply_ntt(&matrix[j][i], &y[j]));
            }
            inverse_ntt(&mut sum);
            add(&mut sum, &e1[i]);
            u.push(sum);
        }

        let mut v = [0i32; N];
        for j in 0..K {
            add(&mut v, &multiply_ntt(&t[j], &y[j]));
        }
        inverse_ntt(&mut v);
        add(&mut v, &e2);
        add(&mut v, &decode_message(message));

        let mut c1 = byte_encode(&compress_vector(&u, DU), DU);
        let c2 = byte_encode(&compress_vector(&[v], DV), DV);
        c1.extend_from_slice(&c2);
        c1
    }

    fn pke_decrypt(decryption_key: &[u8], ciphertext: &[u8]) -> [u8; 32] {
        let c1 = &ciphertext[..32 * DU * K];
        let c2 = &ciphertext[32 * DU * K..];
        let u = decompress_vector(&byte_decode(c1, K, DU), DU);
        let v = decompress_vector(&byte_decode(c2, 1, DV), DV)[0];
        let s = byte_decode(decryption_key, K, 12);

        let mut sum = [0i32; N];
        for j in 0..K {
            let mut u_hat = u[j];
            ntt(&mut u_hat);
            add(&mut sum, &multiply_ntt(&s[j], &u_hat));
        }
        inverse_ntt(&mut sum);
        let mut w = [0i32; N];
        for i in 0..N {
            w[i] = reduce(v[i] - sum[i]);
        }
        encode_message(&w)
    }

    fn fixed_time_equals(a: &[u8], b: &[u8]) -> bool {
        if a.len() != b.len() {
            return false;
        }
        let mut difference = 0u8;
        for i in 0..a.len() {
            difference |= a[i] ^ b[i];
        }
        difference == 0
    }

    pub fn key_gen_internal(d: &[u8], z: &[u8]) -> (Vec<u8>, Vec<u8>) {
        let (encryption_key, decryption_key) = pke_keygen(d);
        let mut private_key = decryption_key;
        private_key.extend_from_slice(&encryption_key);
        private_key.extend_from_slice(&keccak::sha3_256(&encryption_key));
        private_key.extend_from_slice(z);
        (encryption_key, private_key)
    }

    pub fn generate_key_pair() -> (Vec<u8>, Vec<u8>) {
        let d = super::random::bytes(32);
        let z = super::random::bytes(32);
        key_gen_internal(&d, &z)
    }

    pub fn encapsulate_internal(public_key: &[u8], message: &[u8]) -> (Vec<u8>, Vec<u8>) {
        let mut input = message.to_vec();
        input.extend_from_slice(&keccak::sha3_256(public_key));
        let g = keccak::sha3_512(&input);
        let shared_secret = g[..32].to_vec();
        let randomness = &g[32..];
        let ciphertext = pke_encrypt(public_key, message, randomness);
        (shared_secret, ciphertext)
    }

    pub fn encapsulate(public_key: &[u8]) -> (Vec<u8>, Vec<u8>) {
        assert_eq!(public_key.len(), PUBLIC_KEY_SIZE, "the public key has the wrong size");
        encapsulate_internal(public_key, &super::random::bytes(32))
    }

    pub fn decapsulate(private_key: &[u8], ciphertext: &[u8]) -> Vec<u8> {
        assert_eq!(private_key.len(), PRIVATE_KEY_SIZE, "the private key has the wrong size");
        assert_eq!(ciphertext.len(), CIPHERTEXT_SIZE, "the ciphertext has the wrong size");
        let decryption_key = &private_key[..384 * K];
        let encryption_key = &private_key[384 * K..768 * K + 32];
        let hash = &private_key[768 * K + 32..768 * K + 64];
        let z = &private_key[768 * K + 64..];

        let message = pke_decrypt(decryption_key, ciphertext);
        let mut input = message.to_vec();
        input.extend_from_slice(hash);
        let g = keccak::sha3_512(&input);
        let shared_secret = g[..32].to_vec();
        let randomness = &g[32..];
        let mut reject_input = z.to_vec();
        reject_input.extend_from_slice(ciphertext);
        let reject_secret = keccak::shake256(&reject_input, 32);
        let recomputed = pke_encrypt(encryption_key, &message, randomness);

        if fixed_time_equals(ciphertext, &recomputed) {
            shared_secret
        } else {
            reject_secret
        }
    }
}

// ============================================================ ChaCha20-Poly1305 (RFC 8439)

pub mod cipher {
    fn quarter_round(s: &mut [u32; 16], a: usize, b: usize, c: usize, d: usize) {
        s[a] = s[a].wrapping_add(s[b]); s[d] = (s[d] ^ s[a]).rotate_left(16);
        s[c] = s[c].wrapping_add(s[d]); s[b] = (s[b] ^ s[c]).rotate_left(12);
        s[a] = s[a].wrapping_add(s[b]); s[d] = (s[d] ^ s[a]).rotate_left(8);
        s[c] = s[c].wrapping_add(s[d]); s[b] = (s[b] ^ s[c]).rotate_left(7);
    }

    fn chacha20(key: &[u8; 32], nonce: &[u8; 12], counter: u32, input: &[u8], output: &mut [u8]) {
        let mut state = [0u32; 16];
        state[0] = 0x61707865; state[1] = 0x3320646e; state[2] = 0x79622d32; state[3] = 0x6b206574;
        for i in 0..8 {
            state[4 + i] = u32::from_le_bytes([key[4 * i], key[4 * i + 1], key[4 * i + 2], key[4 * i + 3]]);
        }
        state[12] = counter;
        for i in 0..3 {
            state[13 + i] = u32::from_le_bytes([nonce[4 * i], nonce[4 * i + 1], nonce[4 * i + 2], nonce[4 * i + 3]]);
        }

        let mut offset = 0;
        while offset < input.len() {
            let mut working = state;
            for _ in 0..10 {
                quarter_round(&mut working, 0, 4, 8, 12);
                quarter_round(&mut working, 1, 5, 9, 13);
                quarter_round(&mut working, 2, 6, 10, 14);
                quarter_round(&mut working, 3, 7, 11, 15);
                quarter_round(&mut working, 0, 5, 10, 15);
                quarter_round(&mut working, 1, 6, 11, 12);
                quarter_round(&mut working, 2, 7, 8, 13);
                quarter_round(&mut working, 3, 4, 9, 14);
            }
            let mut block = [0u8; 64];
            for i in 0..16 {
                block[4 * i..4 * i + 4].copy_from_slice(&working[i].wrapping_add(state[i]).to_le_bytes());
            }
            let take = core::cmp::min(64, input.len() - offset);
            for i in 0..take {
                output[offset + i] = input[offset + i] ^ block[i];
            }
            offset += take;
            state[12] = state[12].wrapping_add(1);
        }
    }

    fn poly1305(key: &[u8; 32], message: &[u8]) -> [u8; 16] {
        let t0 = u32::from_le_bytes([key[0], key[1], key[2], key[3]]) as u64;
        let t1 = u32::from_le_bytes([key[4], key[5], key[6], key[7]]) as u64;
        let t2 = u32::from_le_bytes([key[8], key[9], key[10], key[11]]) as u64;
        let t3 = u32::from_le_bytes([key[12], key[13], key[14], key[15]]) as u64;

        let r0 = t0 & 0x3ffffff;
        let r1 = ((t0 >> 26) | (t1 << 6)) & 0x3ffff03;
        let r2 = ((t1 >> 20) | (t2 << 12)) & 0x3ffc0ff;
        let r3 = ((t2 >> 14) | (t3 << 18)) & 0x3f03fff;
        let r4 = (t3 >> 8) & 0x00fffff;
        let (s1, s2, s3, s4) = (r1 * 5, r2 * 5, r3 * 5, r4 * 5);

        let (mut h0, mut h1, mut h2, mut h3, mut h4) = (0u64, 0u64, 0u64, 0u64, 0u64);

        // Poly1305 is used here only through the AEAD construction, whose message is already padded to whole
        // 16-byte blocks, so every block is full and the high bit always sits just past the sixteenth byte.
        let mut offset = 0;
        while offset < message.len() {
            let block = &message[offset..offset + 16];
            let m0 = u32::from_le_bytes([block[0], block[1], block[2], block[3]]) as u64;
            let m1 = u32::from_le_bytes([block[4], block[5], block[6], block[7]]) as u64;
            let m2 = u32::from_le_bytes([block[8], block[9], block[10], block[11]]) as u64;
            let m3 = u32::from_le_bytes([block[12], block[13], block[14], block[15]]) as u64;

            h0 += m0 & 0x3ffffff;
            h1 += ((m0 >> 26) | (m1 << 6)) & 0x3ffffff;
            h2 += ((m1 >> 20) | (m2 << 12)) & 0x3ffffff;
            h3 += ((m2 >> 14) | (m3 << 18)) & 0x3ffffff;
            h4 += (m3 >> 8) | (1 << 24);

            let d0 = h0 * r0 + h1 * s4 + h2 * s3 + h3 * s2 + h4 * s1;
            let d1 = h0 * r1 + h1 * r0 + h2 * s4 + h3 * s3 + h4 * s2;
            let d2 = h0 * r2 + h1 * r1 + h2 * r0 + h3 * s4 + h4 * s3;
            let d3 = h0 * r3 + h1 * r2 + h2 * r1 + h3 * r0 + h4 * s4;
            let d4 = h0 * r4 + h1 * r3 + h2 * r2 + h3 * r1 + h4 * r0;

            let mut carry = d0 >> 26; h0 = d0 & 0x3ffffff;
            let d1 = d1 + carry; carry = d1 >> 26; h1 = d1 & 0x3ffffff;
            let d2 = d2 + carry; carry = d2 >> 26; h2 = d2 & 0x3ffffff;
            let d3 = d3 + carry; carry = d3 >> 26; h3 = d3 & 0x3ffffff;
            let d4 = d4 + carry; carry = d4 >> 26; h4 = d4 & 0x3ffffff;
            h0 += carry * 5; carry = h0 >> 26; h0 &= 0x3ffffff; h1 += carry;

            offset += 16;
        }

        // Final reduction.
        let mut carry = h1 >> 26; h1 &= 0x3ffffff; h2 += carry;
        carry = h2 >> 26; h2 &= 0x3ffffff; h3 += carry;
        carry = h3 >> 26; h3 &= 0x3ffffff; h4 += carry;
        carry = h4 >> 26; h4 &= 0x3ffffff; h0 += carry * 5;
        carry = h0 >> 26; h0 &= 0x3ffffff; h1 += carry;

        // Compute h - p to see whether to subtract.
        let mut g0 = h0 + 5; let mut c = g0 >> 26; g0 &= 0x3ffffff;
        let mut g1 = h1 + c; c = g1 >> 26; g1 &= 0x3ffffff;
        let mut g2 = h2 + c; c = g2 >> 26; g2 &= 0x3ffffff;
        let mut g3 = h3 + c; c = g3 >> 26; g3 &= 0x3ffffff;
        let g4 = (h4 + c).wrapping_sub(1 << 26);

        // If g4 did not borrow (bit 63 clear), h >= p, so use g.
        let mask = 0u64.wrapping_sub((g4 >> 63) ^ 1); // all ones when g4 has no borrow
        let nmask = !mask;
        h0 = (h0 & nmask) | (g0 & mask);
        h1 = (h1 & nmask) | (g1 & mask);
        h2 = (h2 & nmask) | (g2 & mask);
        h3 = (h3 & nmask) | (g3 & mask);
        h4 = (h4 & nmask) | ((g4 & 0x3ffffff) & mask);

        // Serialise h + s (the second half of the key) into 16 bytes.
        let f0 = h0 | (h1 << 26);
        let f1 = (h1 >> 6) | (h2 << 20);
        let f2 = (h2 >> 12) | (h3 << 14);
        let f3 = (h3 >> 18) | (h4 << 8);
        let words = [f0 & 0xffffffff, f1 & 0xffffffff, f2 & 0xffffffff, f3 & 0xffffffff];

        let s0 = u32::from_le_bytes([key[16], key[17], key[18], key[19]]) as u64;
        let s1v = u32::from_le_bytes([key[20], key[21], key[22], key[23]]) as u64;
        let s2v = u32::from_le_bytes([key[24], key[25], key[26], key[27]]) as u64;
        let s3v = u32::from_le_bytes([key[28], key[29], key[30], key[31]]) as u64;
        let adds = [s0, s1v, s2v, s3v];

        let mut tag = [0u8; 16];
        let mut carry2 = 0u64;
        for i in 0..4 {
            let sum = words[i] + adds[i] + carry2;
            tag[4 * i..4 * i + 4].copy_from_slice(&((sum & 0xffffffff) as u32).to_le_bytes());
            carry2 = sum >> 32;
        }
        tag
    }

    fn mac_data(aad: &[u8], cipher: &[u8]) -> Vec<u8> {
        let aad_blocks = (aad.len() + 15) / 16 * 16;
        let cipher_blocks = (cipher.len() + 15) / 16 * 16;
        let mut message = vec![0u8; aad_blocks + cipher_blocks + 16];
        message[..aad.len()].copy_from_slice(aad);
        message[aad_blocks..aad_blocks + cipher.len()].copy_from_slice(cipher);
        message[aad_blocks + cipher_blocks..aad_blocks + cipher_blocks + 8]
            .copy_from_slice(&(aad.len() as u64).to_le_bytes());
        message[aad_blocks + cipher_blocks + 8..]
            .copy_from_slice(&(cipher.len() as u64).to_le_bytes());
        message
    }

    fn one_time_key(key: &[u8; 32], nonce: &[u8; 12]) -> [u8; 32] {
        let mut block = [0u8; 64];
        chacha20(key, nonce, 0, &[0u8; 64], &mut block);
        let mut otk = [0u8; 32];
        otk.copy_from_slice(&block[..32]);
        otk
    }

    pub fn encrypt(key: &[u8; 32], nonce: &[u8; 12], plaintext: &[u8], aad: &[u8]) -> (Vec<u8>, [u8; 16]) {
        let mut cipher = vec![0u8; plaintext.len()];
        chacha20(key, nonce, 1, plaintext, &mut cipher);
        let tag = poly1305(&one_time_key(key, nonce), &mac_data(aad, &cipher));
        (cipher, tag)
    }

    pub fn decrypt(key: &[u8; 32], nonce: &[u8; 12], cipher: &[u8], tag: &[u8; 16], aad: &[u8]) -> Option<Vec<u8>> {
        let expected = poly1305(&one_time_key(key, nonce), &mac_data(aad, cipher));
        let mut difference = 0u8;
        for i in 0..16 {
            difference |= expected[i] ^ tag[i];
        }
        if difference != 0 {
            return None;
        }
        let mut plaintext = vec![0u8; cipher.len()];
        chacha20(key, nonce, 1, cipher, &mut plaintext);
        Some(plaintext)
    }
}

// ============================================================ a little randomness, from the system

pub mod random {
    use std::cell::RefCell;
    use std::time::{SystemTime, UNIX_EPOCH};

    // A ChaCha-based generator seeded from the operating system when it can be read, and from several changing
    // values otherwise. Good enough for keys and nonces in this homemade library.
    thread_local! {
        static STATE: RefCell<[u64; 4]> = RefCell::new(seed());
    }

    fn seed() -> [u64; 4] {
        let mut s = [0u64; 4];
        // Try the operating system's own source first.
        if read_os(&mut s) {
            return s;
        }
        let now = SystemTime::now().duration_since(UNIX_EPOCH).unwrap();
        let address = &s as *const _ as u64;
        s[0] = now.as_nanos() as u64;
        s[1] = now.as_secs().wrapping_mul(0x9e3779b97f4a7c15) ^ address;
        s[2] = std::process::id() as u64 ^ address.rotate_left(17);
        s[3] = (now.subsec_nanos() as u64).wrapping_mul(0xbf58476d1ce4e5b9) ^ address.rotate_left(33);
        s
    }

    #[cfg(unix)]
    fn read_os(out: &mut [u64; 4]) -> bool {
        use std::io::Read;
        if let Ok(mut file) = std::fs::File::open("/dev/urandom") {
            let mut bytes = [0u8; 32];
            if file.read_exact(&mut bytes).is_ok() {
                for i in 0..4 {
                    out[i] = u64::from_le_bytes([bytes[8 * i], bytes[8 * i + 1], bytes[8 * i + 2], bytes[8 * i + 3],
                        bytes[8 * i + 4], bytes[8 * i + 5], bytes[8 * i + 6], bytes[8 * i + 7]]);
                }
                return true;
            }
        }
        false
    }

    #[cfg(not(unix))]
    fn read_os(_out: &mut [u64; 4]) -> bool {
        false
    }

    fn next(state: &mut [u64; 4]) -> u64 {
        // xoshiro256**.
        let result = state[1].wrapping_mul(5).rotate_left(7).wrapping_mul(9);
        let t = state[1] << 17;
        state[2] ^= state[0];
        state[3] ^= state[1];
        state[1] ^= state[2];
        state[0] ^= state[3];
        state[2] ^= t;
        state[3] = state[3].rotate_left(45);
        result
    }

    pub fn bytes(length: usize) -> Vec<u8> {
        STATE.with(|state| {
            let mut state = state.borrow_mut();
            let mut output = vec![0u8; length];
            let mut offset = 0;
            while offset < length {
                let value = next(&mut state).to_le_bytes();
                let take = core::cmp::min(8, length - offset);
                output[offset..offset + take].copy_from_slice(&value[..take]);
                offset += take;
            }
            output
        })
    }
}

// ============================================================ a secure TCP channel, keyed by ML-KEM

pub mod channel {
    use super::{cipher, hash, mlkem, random};
    use std::io::{self, Read, Write};
    use std::net::{TcpListener, TcpStream, ToSocketAddrs};

    /// An open, encrypted connection. Each message is sealed with ChaCha20-Poly1305 under the session key.
    pub struct SecureChannel {
        stream: TcpStream,
        key: [u8; 32],
    }

    impl SecureChannel {
        /// Connects to a server (IPv4 or IPv6) and agrees on a session key with ML-KEM.
        pub fn connect<A: ToSocketAddrs>(address: A) -> io::Result<SecureChannel> {
            let mut stream = TcpStream::connect(address)?;
            let public_key = read_frame(&mut stream)?;
            let (secret, ciphertext) = mlkem::encapsulate(&public_key);
            write_frame(&mut stream, &ciphertext)?;
            let key = derive(&secret);
            Ok(SecureChannel { stream, key })
        }

        /// Accepts one encrypted connection on a bound listener, playing the ML-KEM server side.
        pub fn accept(listener: &TcpListener) -> io::Result<SecureChannel> {
            let (mut stream, _) = listener.accept()?;
            let (public_key, private_key) = mlkem::generate_key_pair();
            write_frame(&mut stream, &public_key)?;
            let ciphertext = read_frame(&mut stream)?;
            let secret = mlkem::decapsulate(&private_key, &ciphertext);
            let key = derive(&secret);
            Ok(SecureChannel { stream, key })
        }

        /// Sends one whole message, encrypted.
        pub fn send(&mut self, message: &[u8]) -> io::Result<()> {
            let mut nonce = [0u8; 12];
            nonce.copy_from_slice(&random::bytes(12));
            let (cipher, tag) = cipher::encrypt(&self.key, &nonce, message, &[]);
            let mut frame = Vec::with_capacity(12 + 16 + cipher.len());
            frame.extend_from_slice(&nonce);
            frame.extend_from_slice(&tag);
            frame.extend_from_slice(&cipher);
            write_frame(&mut self.stream, &frame)
        }

        /// Receives one whole message, or None when the other end has closed.
        pub fn receive(&mut self) -> io::Result<Option<Vec<u8>>> {
            let frame = match read_frame_option(&mut self.stream)? {
                Some(frame) => frame,
                None => return Ok(None),
            };
            if frame.len() < 28 {
                return Err(io::Error::new(io::ErrorKind::InvalidData, "the message is too short"));
            }
            let mut nonce = [0u8; 12];
            nonce.copy_from_slice(&frame[..12]);
            let mut tag = [0u8; 16];
            tag.copy_from_slice(&frame[12..28]);
            cipher::decrypt(&self.key, &nonce, &frame[28..], &tag, &[])
                .map(Some)
                .ok_or_else(|| io::Error::new(io::ErrorKind::InvalidData, "the message was changed or the key is wrong"))
        }
    }

    /// Listens on an address, over IPv4 and IPv6 where the system allows it (bind "[::]:0" or "0.0.0.0:0").
    pub fn listen<A: ToSocketAddrs>(address: A) -> io::Result<TcpListener> {
        TcpListener::bind(address)
    }

    fn derive(secret: &[u8]) -> [u8; 32] {
        hash::hkdf_sha256(secret, b"MCPSoftMaker ML-KEM channel")
    }

    const MAX_FRAME: usize = 64 * 1024 * 1024;

    fn write_frame(stream: &mut TcpStream, data: &[u8]) -> io::Result<()> {
        stream.write_all(&(data.len() as u32).to_be_bytes())?;
        stream.write_all(data)?;
        stream.flush()
    }

    fn read_frame(stream: &mut TcpStream) -> io::Result<Vec<u8>> {
        read_frame_option(stream)?.ok_or_else(|| io::Error::new(io::ErrorKind::UnexpectedEof, "the connection closed"))
    }

    fn read_frame_option(stream: &mut TcpStream) -> io::Result<Option<Vec<u8>>> {
        let mut header = [0u8; 4];
        let mut read = 0;
        while read < 4 {
            match stream.read(&mut header[read..])? {
                0 if read == 0 => return Ok(None),
                0 => return Err(io::Error::new(io::ErrorKind::UnexpectedEof, "the connection closed in a header")),
                n => read += n,
            }
        }
        let length = u32::from_be_bytes(header) as usize;
        if length > MAX_FRAME {
            return Err(io::Error::new(io::ErrorKind::InvalidData, "the announced length is too large"));
        }
        let mut data = vec![0u8; length];
        stream.read_exact(&mut data)?;
        Ok(Some(data))
    }
}
