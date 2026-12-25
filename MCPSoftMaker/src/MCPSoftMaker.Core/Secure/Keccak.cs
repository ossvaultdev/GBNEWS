namespace MCPSoftMaker.Core.Secure;

/// <summary>
/// The Keccak sponge and the SHA-3 and SHAKE functions built on it, written from scratch so the programs
/// depend on no cryptographic service of the system. This is the only hash used by the homemade ML-KEM.
/// </summary>
public static class Keccak
{
    private static readonly ulong[] RoundConstants =
    [
        0x0000000000000001UL, 0x0000000000008082UL, 0x800000000000808aUL, 0x8000000080008000UL,
        0x000000000000808bUL, 0x0000000080000001UL, 0x8000000080008081UL, 0x8000000000008009UL,
        0x000000000000008aUL, 0x0000000000000088UL, 0x0000000080008009UL, 0x000000008000000aUL,
        0x000000008000808bUL, 0x800000000000008bUL, 0x8000000000008089UL, 0x8000000000008003UL,
        0x8000000000008002UL, 0x8000000000000080UL, 0x000000000000800aUL, 0x800000008000000aUL,
        0x8000000080008081UL, 0x8000000000008080UL, 0x0000000080000001UL, 0x8000000080008008UL
    ];

    private static readonly int[] RotationOffsets =
    [
         0,  1, 62, 28, 27,
        36, 44,  6, 55, 20,
         3, 10, 43, 25, 39,
        41, 45, 15, 21,  8,
        18,  2, 61, 56, 14
    ];

    private static void Permute(ulong[] state)
    {
        for (var round = 0; round < 24; round++)
        {
            // Theta.
            var c = new ulong[5];
            for (var x = 0; x < 5; x++) c[x] = state[x] ^ state[x + 5] ^ state[x + 10] ^ state[x + 15] ^ state[x + 20];
            var d = new ulong[5];
            for (var x = 0; x < 5; x++) d[x] = c[(x + 4) % 5] ^ ulong.RotateLeft(c[(x + 1) % 5], 1);
            for (var x = 0; x < 5; x++)
                for (var y = 0; y < 5; y++)
                    state[x + 5 * y] ^= d[x];

            // Rho and Pi.
            var b = new ulong[25];
            for (var x = 0; x < 5; x++)
                for (var y = 0; y < 5; y++)
                    b[y + 5 * ((2 * x + 3 * y) % 5)] = ulong.RotateLeft(state[x + 5 * y], RotationOffsets[x + 5 * y]);

            // Chi.
            for (var x = 0; x < 5; x++)
                for (var y = 0; y < 5; y++)
                    state[x + 5 * y] = b[x + 5 * y] ^ (~b[(x + 1) % 5 + 5 * y] & b[(x + 2) % 5 + 5 * y]);

            // Iota.
            state[0] ^= RoundConstants[round];
        }
    }

    /// <summary>The sponge: absorbs the message with the given padding, then squeezes the wanted number of bytes.</summary>
    private static byte[] Sponge(ReadOnlySpan<byte> message, int rateBytes, byte domain, int outputBytes)
    {
        var state = new ulong[25];
        var block = new byte[rateBytes];

        // Absorb the full blocks.
        var offset = 0;
        while (message.Length - offset >= rateBytes)
        {
            Absorb(state, message.Slice(offset, rateBytes));
            Permute(state);
            offset += rateBytes;
        }

        // The last block, padded with the domain byte and the final bit.
        var remaining = message.Length - offset;
        message.Slice(offset, remaining).CopyTo(block);
        Array.Clear(block, remaining, rateBytes - remaining);
        block[remaining] ^= domain;
        block[rateBytes - 1] ^= 0x80;
        Absorb(state, block);
        Permute(state);

        // Squeeze.
        var output = new byte[outputBytes];
        var produced = 0;
        while (true)
        {
            var take = Math.Min(rateBytes, outputBytes - produced);
            for (var i = 0; i < take; i++) output[produced + i] = (byte)(state[(i / 8)] >> (8 * (i % 8)));
            produced += take;
            if (produced >= outputBytes) break;
            Permute(state);
        }
        return output;

        static void Absorb(ulong[] state, ReadOnlySpan<byte> data)
        {
            for (var i = 0; i < data.Length; i++) state[i / 8] ^= (ulong)data[i] << (8 * (i % 8));
        }
    }

    /// <summary>SHA3-256: 32 bytes.</summary>
    public static byte[] Sha3_256(ReadOnlySpan<byte> message) => Sponge(message, 136, 0x06, 32);

    /// <summary>SHA3-512: 64 bytes.</summary>
    public static byte[] Sha3_512(ReadOnlySpan<byte> message) => Sponge(message, 72, 0x06, 64);

    /// <summary>SHAKE-128, extendable output.</summary>
    public static byte[] Shake128(ReadOnlySpan<byte> message, int outputBytes) => Sponge(message, 168, 0x1f, outputBytes);

    /// <summary>SHAKE-256, extendable output.</summary>
    public static byte[] Shake256(ReadOnlySpan<byte> message, int outputBytes) => Sponge(message, 136, 0x1f, outputBytes);

    /// <summary>A SHAKE-128 reader that gives bytes block by block, for the rejection sampling of ML-KEM.</summary>
    public sealed class Shake128Reader
    {
        private readonly ulong[] _state = new ulong[25];
        private readonly byte[] _buffer = new byte[168];
        private int _position = 168;

        public Shake128Reader(ReadOnlySpan<byte> seed)
        {
            // The seed is shorter than the rate here (34 bytes), so a single padded block is absorbed.
            var block = new byte[168];
            seed.CopyTo(block);
            block[seed.Length] ^= 0x1f;
            block[167] ^= 0x80;
            for (var i = 0; i < 168; i++) _state[i / 8] ^= (ulong)block[i] << (8 * (i % 8));
            Permute(_state);
            Fill();
        }

        private void Fill()
        {
            for (var i = 0; i < 168; i++) _buffer[i] = (byte)(_state[i / 8] >> (8 * (i % 8)));
            _position = 0;
        }

        public void Read(Span<byte> destination)
        {
            var written = 0;
            while (written < destination.Length)
            {
                if (_position == 168)
                {
                    Permute(_state);
                    Fill();
                }
                var take = Math.Min(destination.Length - written, 168 - _position);
                _buffer.AsSpan(_position, take).CopyTo(destination.Slice(written, take));
                _position += take;
                written += take;
            }
        }
    }
}
