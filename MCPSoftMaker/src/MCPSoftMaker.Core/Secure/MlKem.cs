using System.Security.Cryptography;

namespace MCPSoftMaker.Core.Secure;

/// <summary>
/// ML-KEM-768, the post-quantum key exchange standardised as FIPS 203, written here from scratch so a program
/// needs no outside package. A key pair is made once; the sender encapsulates a shared secret for the public key,
/// and the owner of the private key decapsulates the same secret. The secret then keys a normal cipher such as
/// AES-GCM (see <see cref="Crypto"/>). The hash is the homemade <see cref="Keccak"/>, so nothing here depends on
/// the cryptography of the system. This is a homemade build for this product: audit it before a high-stakes use.
/// </summary>
public static class MlKem
{
    private const int N = 256;      // Coefficients of a polynomial.
    private const int Q = 3329;     // The modulus.
    private const int K = 3;        // Module rank of ML-KEM-768.
    private const int Eta1 = 2;
    private const int Eta2 = 2;
    private const int Du = 10;
    private const int Dv = 4;

    /// <summary>Bytes of a public (encapsulation) key.</summary>
    public const int PublicKeySize = 384 * K + 32;          // 1184
    /// <summary>Bytes of a private (decapsulation) key.</summary>
    public const int PrivateKeySize = 768 * K + 96;         // 2400
    /// <summary>Bytes of a ciphertext.</summary>
    public const int CipherTextSize = 32 * (Du * K + Dv);   // 1088
    /// <summary>Bytes of the shared secret.</summary>
    public const int SharedSecretSize = 32;

    private static readonly int[] Zetas = BuildZetas();
    private static readonly int[] PairZetas = BuildPairZetas();

    private static int BitReverse7(int value)
    {
        var reversed = 0;
        for (var i = 0; i < 7; i++) reversed |= ((value >> i) & 1) << (6 - i);
        return reversed;
    }

    private static int Power(int baseValue, int exponent)
    {
        long result = 1, b = baseValue;
        for (; exponent > 0; exponent >>= 1, b = b * b % Q)
            if ((exponent & 1) == 1) result = result * b % Q;
        return (int)result;
    }

    private static int[] BuildZetas()
    {
        var zetas = new int[128];
        for (var i = 0; i < 128; i++) zetas[i] = Power(17, BitReverse7(i));
        return zetas;
    }

    private static int[] BuildPairZetas()
    {
        var zetas = new int[128];
        for (var i = 0; i < 128; i++) zetas[i] = Power(17, 2 * BitReverse7(i) + 1);
        return zetas;
    }

    private static int Reduce(int value) => ((value % Q) + Q) % Q;

    // ---------------------------------------------------------------- number theoretic transform

    private static void Ntt(int[] f)
    {
        var index = 1;
        for (var len = 128; len >= 2; len >>= 1)
        {
            for (var start = 0; start < N; start += 2 * len)
            {
                var zeta = Zetas[index++];
                for (var j = start; j < start + len; j++)
                {
                    var t = (int)((long)zeta * f[j + len] % Q);
                    f[j + len] = Reduce(f[j] - t);
                    f[j] = Reduce(f[j] + t);
                }
            }
        }
    }

    private static void InverseNtt(int[] f)
    {
        var index = 127;
        for (var len = 2; len <= 128; len <<= 1)
        {
            for (var start = 0; start < N; start += 2 * len)
            {
                var zeta = Zetas[index--];
                for (var j = start; j < start + len; j++)
                {
                    var t = f[j];
                    f[j] = Reduce(t + f[j + len]);
                    f[j + len] = (int)((long)zeta * Reduce(f[j + len] - t) % Q);
                }
            }
        }
        for (var i = 0; i < N; i++) f[i] = (int)((long)f[i] * 3303 % Q); // 3303 = 128^-1 mod q.
    }

    /// <summary>Multiplies two polynomials already in the NTT domain.</summary>
    private static int[] MultiplyNtt(int[] a, int[] b)
    {
        var c = new int[N];
        for (var i = 0; i < 128; i++)
        {
            var (a0, a1, b0, b1, gamma) = (a[2 * i], a[2 * i + 1], b[2 * i], b[2 * i + 1], PairZetas[i]);
            c[2 * i] = (int)(((long)a0 * b0 + (long)a1 * b1 % Q * gamma) % Q);
            c[2 * i + 1] = (int)(((long)a0 * b1 + (long)a1 * b0) % Q);
        }
        return c;
    }

    private static void Add(int[] into, int[] other)
    {
        for (var i = 0; i < N; i++) into[i] = Reduce(into[i] + other[i]);
    }

    // ---------------------------------------------------------------- sampling

    /// <summary>Rejection sampling of a polynomial already in the NTT domain, from a 34-byte seed.</summary>
    private static int[] SampleNtt(byte[] seed)
    {
        var reader = new Keccak.Shake128Reader(seed);
        var f = new int[N];
        var three = new byte[3];
        var count = 0;
        while (count < N)
        {
            reader.Read(three);
            var d1 = three[0] | ((three[1] & 0x0F) << 8);
            var d2 = (three[1] >> 4) | (three[2] << 4);
            if (d1 < Q && count < N) f[count++] = d1;
            if (d2 < Q && count < N) f[count++] = d2;
        }
        return f;
    }

    /// <summary>Centred binomial sampling of a polynomial from a seed and a counter.</summary>
    private static int[] SampleCbd(byte[] seed, byte counter, int eta)
    {
        var input = new byte[seed.Length + 1];
        seed.CopyTo(input, 0);
        input[seed.Length] = counter;
        var bytes = Keccak.Shake256(input, 64 * eta);

        var f = new int[N];
        var bit = 0;
        for (var i = 0; i < N; i++)
        {
            int x = 0, y = 0;
            for (var j = 0; j < eta; j++) { x += ReadBit(bytes, bit++); }
            for (var j = 0; j < eta; j++) { y += ReadBit(bytes, bit++); }
            f[i] = Reduce(x - y);
        }
        return f;

        static int ReadBit(byte[] data, int position) => (data[position >> 3] >> (position & 7)) & 1;
    }

    // ---------------------------------------------------------------- compression and encoding

    private static int Compress(int x, int d) => (int)(((long)x * (1L << (d + 1)) + Q) / (2L * Q)) & ((1 << d) - 1);

    private static int Decompress(int y, int d) => (int)(((long)y * (2L * Q) + (1L << d)) / (1L << (d + 1)));

    private static byte[] ByteEncode(int[][] vector, int d)
    {
        var output = new byte[vector.Length * 32 * d];
        var bit = 0;
        foreach (var poly in vector)
            foreach (var coefficient in poly)
                for (var i = 0; i < d; i++)
                {
                    if (((coefficient >> i) & 1) == 1) output[bit >> 3] |= (byte)(1 << (bit & 7));
                    bit++;
                }
        return output;
    }

    private static int[][] ByteDecode(ReadOnlySpan<byte> bytes, int count, int d)
    {
        var vector = new int[count][];
        var mask = d == 12 ? 0xFFF : (1 << d) - 1;
        var bit = 0;
        for (var p = 0; p < count; p++)
        {
            var poly = new int[N];
            for (var i = 0; i < N; i++)
            {
                var value = 0;
                for (var j = 0; j < d; j++)
                {
                    value |= ((bytes[bit >> 3] >> (bit & 7)) & 1) << j;
                    bit++;
                }
                poly[i] = (value & mask) % (d == 12 ? Q : 1 << d);
            }
            vector[p] = poly;
        }
        return vector;
    }

    private static int[][] CompressVector(int[][] vector, int d)
    {
        var result = new int[vector.Length][];
        for (var p = 0; p < vector.Length; p++)
        {
            result[p] = new int[N];
            for (var i = 0; i < N; i++) result[p][i] = Compress(vector[p][i], d);
        }
        return result;
    }

    private static int[][] DecompressVector(int[][] vector, int d)
    {
        var result = new int[vector.Length][];
        for (var p = 0; p < vector.Length; p++)
        {
            result[p] = new int[N];
            for (var i = 0; i < N; i++) result[p][i] = Decompress(vector[p][i], d);
        }
        return result;
    }

    // ---------------------------------------------------------------- the matrix

    private static int[][][] BuildMatrix(byte[] rho)
    {
        var matrix = new int[K][][];
        for (var i = 0; i < K; i++)
        {
            matrix[i] = new int[K][];
            for (var j = 0; j < K; j++)
            {
                var seed = new byte[34];
                rho.CopyTo(seed, 0);
                seed[32] = (byte)j;
                seed[33] = (byte)i;
                matrix[i][j] = SampleNtt(seed);
            }
        }
        return matrix;
    }

    // ---------------------------------------------------------------- the inner public-key scheme (K-PKE)

    private static (byte[] EncryptionKey, byte[] DecryptionKey) PkeKeyGen(byte[] seed)
    {
        var expanded = new byte[33];
        seed.CopyTo(expanded, 0);
        expanded[32] = K;
        var g = Keccak.Sha3_512(expanded);
        var rho = g[..32];
        var sigma = g[32..];

        var matrix = BuildMatrix(rho);

        byte counter = 0;
        var s = new int[K][];
        var e = new int[K][];
        for (var i = 0; i < K; i++) s[i] = SampleCbd(sigma, counter++, Eta1);
        for (var i = 0; i < K; i++) e[i] = SampleCbd(sigma, counter++, Eta1);
        foreach (var poly in s) Ntt(poly);
        foreach (var poly in e) Ntt(poly);

        var t = new int[K][];
        for (var i = 0; i < K; i++)
        {
            var sum = new int[N];
            for (var j = 0; j < K; j++) Add(sum, MultiplyNtt(matrix[i][j], s[j]));
            Add(sum, e[i]);
            t[i] = sum;
        }

        var encryptionKey = Concat(ByteEncode(t, 12), rho);
        var decryptionKey = ByteEncode(s, 12);
        return (encryptionKey, decryptionKey);
    }

    private static byte[] PkeEncrypt(byte[] encryptionKey, byte[] message, byte[] randomness)
    {
        var t = ByteDecode(encryptionKey.AsSpan(0, 384 * K), K, 12);
        var rho = encryptionKey[(384 * K)..];
        var matrix = BuildMatrix(rho);

        byte counter = 0;
        var y = new int[K][];
        var e1 = new int[K][];
        for (var i = 0; i < K; i++) y[i] = SampleCbd(randomness, counter++, Eta1);
        for (var i = 0; i < K; i++) e1[i] = SampleCbd(randomness, counter++, Eta2);
        var e2 = SampleCbd(randomness, counter, Eta2);
        foreach (var poly in y) Ntt(poly);

        // u = NTT^-1(A^T . y_hat) + e1.
        var u = new int[K][];
        for (var i = 0; i < K; i++)
        {
            var sum = new int[N];
            for (var j = 0; j < K; j++) Add(sum, MultiplyNtt(matrix[j][i], y[j]));
            InverseNtt(sum);
            Add(sum, e1[i]);
            u[i] = sum;
        }

        // v = NTT^-1(t_hat^T . y_hat) + e2 + Decompress_1(message).
        var v = new int[N];
        for (var j = 0; j < K; j++) Add(v, MultiplyNtt(t[j], y[j]));
        InverseNtt(v);
        Add(v, e2);
        var mu = DecodeMessage(message);
        Add(v, mu);

        var c1 = ByteEncode(CompressVector(u, Du), Du);
        var c2 = ByteEncode(CompressVector([v], Dv), Dv);
        return Concat(c1, c2);
    }

    private static byte[] PkeDecrypt(byte[] decryptionKey, byte[] cipherText)
    {
        var c1 = cipherText.AsSpan(0, 32 * Du * K);
        var c2 = cipherText.AsSpan(32 * Du * K);
        var u = DecompressVector(ByteDecode(c1, K, Du), Du);
        var v = DecompressVector(ByteDecode(c2, 1, Dv), Dv)[0];
        var s = ByteDecode(decryptionKey, K, 12);

        var sum = new int[N];
        for (var j = 0; j < K; j++)
        {
            var uHat = (int[])u[j].Clone();
            Ntt(uHat);
            Add(sum, MultiplyNtt(s[j], uHat));
        }
        InverseNtt(sum);
        var w = new int[N];
        for (var i = 0; i < N; i++) w[i] = Reduce(v[i] - sum[i]);
        return EncodeMessage(w);
    }

    private static int[] DecodeMessage(byte[] message)
    {
        var mu = new int[N];
        for (var i = 0; i < N; i++) mu[i] = Decompress((message[i >> 3] >> (i & 7)) & 1, 1);
        return mu;
    }

    private static byte[] EncodeMessage(int[] w)
    {
        var message = new byte[32];
        for (var i = 0; i < N; i++)
            if (Compress(w[i], 1) == 1)
                message[i >> 3] |= (byte)(1 << (i & 7));
        return message;
    }

    // ---------------------------------------------------------------- the key-encapsulation mechanism

    /// <summary>A fresh ML-KEM-768 key pair. Keep the private key secret; share the public key.</summary>
    public static (byte[] PublicKey, byte[] PrivateKey) GenerateKeyPair()
    {
        var d = RandomNumberGenerator.GetBytes(32);
        var z = RandomNumberGenerator.GetBytes(32);
        return KeyGenInternal(d, z);
    }

    internal static (byte[] PublicKey, byte[] PrivateKey) KeyGenInternal(byte[] d, byte[] z)
    {
        var (encryptionKey, decryptionKey) = PkeKeyGen(d);
        var privateKey = Concat(decryptionKey, encryptionKey, Keccak.Sha3_256(encryptionKey), z);
        return (encryptionKey, privateKey);
    }

    /// <summary>Makes a shared secret for a public key, and the ciphertext that lets its owner find the same secret.</summary>
    public static (byte[] SharedSecret, byte[] CipherText) Encapsulate(byte[] publicKey)
    {
        if (publicKey is not { Length: PublicKeySize }) throw new ArgumentException($"The public key must be {PublicKeySize} bytes.", nameof(publicKey));
        return EncapsulateInternal(publicKey, RandomNumberGenerator.GetBytes(32));
    }

    internal static (byte[] SharedSecret, byte[] CipherText) EncapsulateInternal(byte[] publicKey, byte[] message)
    {
        var g = Keccak.Sha3_512(Concat(message, Keccak.Sha3_256(publicKey)));
        var sharedSecret = g[..32];
        var randomness = g[32..];
        var cipherText = PkeEncrypt(publicKey, message, randomness);
        return (sharedSecret, cipherText);
    }

    /// <summary>Finds the shared secret from a ciphertext with the private key. A wrong ciphertext gives a different, useless secret.</summary>
    public static byte[] Decapsulate(byte[] privateKey, byte[] cipherText)
    {
        if (privateKey is not { Length: PrivateKeySize }) throw new ArgumentException($"The private key must be {PrivateKeySize} bytes.", nameof(privateKey));
        if (cipherText is not { Length: CipherTextSize }) throw new ArgumentException($"The ciphertext must be {CipherTextSize} bytes.", nameof(cipherText));

        var decryptionKey = privateKey[..(384 * K)];
        var encryptionKey = privateKey[(384 * K)..(768 * K + 32)];
        var hash = privateKey[(768 * K + 32)..(768 * K + 64)];
        var z = privateKey[(768 * K + 64)..];

        var message = PkeDecrypt(decryptionKey, cipherText);
        var g = Keccak.Sha3_512(Concat(message, hash));
        var sharedSecret = g[..32];
        var randomness = g[32..];
        var rejectSecret = Keccak.Shake256(Concat(z, cipherText), 32);
        var recomputed = PkeEncrypt(encryptionKey, message, randomness);

        var equal = CryptographicOperations.FixedTimeEquals(cipherText, recomputed);
        return equal ? sharedSecret : rejectSecret;
    }

    private static byte[] Concat(params byte[][] parts)
    {
        var output = new byte[parts.Sum(p => p.Length)];
        var offset = 0;
        foreach (var part in parts)
        {
            part.CopyTo(output, offset);
            offset += part.Length;
        }
        return output;
    }
}
