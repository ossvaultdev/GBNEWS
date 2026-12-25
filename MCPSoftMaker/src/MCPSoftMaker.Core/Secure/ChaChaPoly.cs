using System.Buffers.Binary;
using System.Numerics;
using System.Security.Cryptography;

namespace MCPSoftMaker.Core.Secure;

/// <summary>
/// ChaCha20-Poly1305 (RFC 8439), written from scratch so it works the same on every system, even where the
/// platform offers no ChaCha20. <see cref="Crypto"/> uses it; call it directly only if you need the raw cipher.
/// </summary>
public static class ChaChaPoly
{
    /// <summary>Encrypts and authenticates. Returns the ciphertext and the 16-byte tag.</summary>
    public static (byte[] Cipher, byte[] Tag) Encrypt(byte[] key, byte[] nonce, ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> associated)
    {
        Check(key, nonce);
        var cipher = new byte[plaintext.Length];
        ChaCha20(key, nonce, 1, plaintext, cipher);
        var tag = Tag(key, nonce, associated, cipher);
        return (cipher, tag);
    }

    /// <summary>Checks the tag and decrypts. Throws when the key is wrong or the data was changed.</summary>
    public static byte[] Decrypt(byte[] key, byte[] nonce, ReadOnlySpan<byte> cipher, byte[] tag, ReadOnlySpan<byte> associated)
    {
        Check(key, nonce);
        var expected = Tag(key, nonce, associated, cipher);
        if (!CryptographicOperations.FixedTimeEquals(expected, tag)) throw new CryptographicException("The data was changed or the key is wrong.");
        var plaintext = new byte[cipher.Length];
        ChaCha20(key, nonce, 1, cipher, plaintext);
        return plaintext;
    }

    private static void Check(byte[] key, byte[] nonce)
    {
        if (key is not { Length: 32 }) throw new ArgumentException("The key must be 32 bytes.", nameof(key));
        if (nonce is not { Length: 12 }) throw new ArgumentException("The nonce must be 12 bytes.", nameof(nonce));
    }

    private static byte[] Tag(byte[] key, byte[] nonce, ReadOnlySpan<byte> associated, ReadOnlySpan<byte> cipher)
    {
        // The one-time Poly1305 key is the first block of the ChaCha20 stream (counter 0).
        var oneTimeKey = new byte[64];
        ChaCha20(key, nonce, 0, new byte[64], oneTimeKey);
        return Poly1305(oneTimeKey.AsSpan(0, 32), associated, cipher);
    }

    // ---------------------------------------------------------------- ChaCha20

    private static void ChaCha20(byte[] key, byte[] nonce, uint counter, ReadOnlySpan<byte> input, Span<byte> output)
    {
        Span<uint> state = stackalloc uint[16];
        state[0] = 0x61707865; state[1] = 0x3320646e; state[2] = 0x79622d32; state[3] = 0x6b206574;
        for (var i = 0; i < 8; i++) state[4 + i] = BinaryPrimitives.ReadUInt32LittleEndian(key.AsSpan(4 * i));
        state[12] = counter;
        for (var i = 0; i < 3; i++) state[13 + i] = BinaryPrimitives.ReadUInt32LittleEndian(nonce.AsSpan(4 * i));

        Span<uint> working = stackalloc uint[16];
        Span<byte> block = stackalloc byte[64];
        var offset = 0;
        while (offset < input.Length)
        {
            state.CopyTo(working);
            for (var round = 0; round < 10; round++)
            {
                QuarterRound(working, 0, 4, 8, 12);
                QuarterRound(working, 1, 5, 9, 13);
                QuarterRound(working, 2, 6, 10, 14);
                QuarterRound(working, 3, 7, 11, 15);
                QuarterRound(working, 0, 5, 10, 15);
                QuarterRound(working, 1, 6, 11, 12);
                QuarterRound(working, 2, 7, 8, 13);
                QuarterRound(working, 3, 4, 9, 14);
            }
            for (var i = 0; i < 16; i++) BinaryPrimitives.WriteUInt32LittleEndian(block[(4 * i)..], working[i] + state[i]);

            var take = Math.Min(64, input.Length - offset);
            for (var i = 0; i < take; i++) output[offset + i] = (byte)(input[offset + i] ^ block[i]);
            offset += take;
            state[12]++;
        }
    }

    private static void QuarterRound(Span<uint> s, int a, int b, int c, int d)
    {
        s[a] += s[b]; s[d] = uint.RotateLeft(s[d] ^ s[a], 16);
        s[c] += s[d]; s[b] = uint.RotateLeft(s[b] ^ s[c], 12);
        s[a] += s[b]; s[d] = uint.RotateLeft(s[d] ^ s[a], 8);
        s[c] += s[d]; s[b] = uint.RotateLeft(s[b] ^ s[c], 7);
    }

    // ---------------------------------------------------------------- Poly1305

    private static readonly BigInteger P = (BigInteger.One << 130) - 5;

    private static byte[] Poly1305(ReadOnlySpan<byte> key, ReadOnlySpan<byte> associated, ReadOnlySpan<byte> cipher)
    {
        var r = Number(key[..16]) & BigInteger.Parse("0ffffffc0ffffffc0ffffffc0fffffff", System.Globalization.NumberStyles.HexNumber);
        var s = Number(key[16..32]);

        // Build the authenticated message: the associated data and the ciphertext, each padded with zeros to a
        // whole 16-byte block, then their two lengths as little-endian 64-bit numbers. Every block is then full.
        var associatedBlocks = (associated.Length + 15) / 16 * 16;
        var cipherBlocks = (cipher.Length + 15) / 16 * 16;
        var message = new byte[associatedBlocks + cipherBlocks + 16];
        associated.CopyTo(message);
        cipher.CopyTo(message.AsSpan(associatedBlocks));
        BinaryPrimitives.WriteUInt64LittleEndian(message.AsSpan(associatedBlocks + cipherBlocks), (ulong)associated.Length);
        BinaryPrimitives.WriteUInt64LittleEndian(message.AsSpan(associatedBlocks + cipherBlocks + 8), (ulong)cipher.Length);

        BigInteger accumulator = 0;
        Span<byte> block = stackalloc byte[17];
        for (var offset = 0; offset < message.Length; offset += 16)
        {
            block.Clear();
            message.AsSpan(offset, 16).CopyTo(block);
            block[16] = 1; // The Poly1305 high bit, just past the sixteenth byte of a full block.
            accumulator = (r * (accumulator + Number(block))) % P;
        }

        accumulator += s;
        var tag = new byte[16];
        var bytes = (accumulator & ((BigInteger.One << 128) - 1)).ToByteArray(isUnsigned: true, isBigEndian: false);
        bytes.AsSpan(0, Math.Min(16, bytes.Length)).CopyTo(tag);
        return tag;
    }

    private static BigInteger Number(ReadOnlySpan<byte> littleEndian) => new(littleEndian, isUnsigned: true, isBigEndian: false);
}
