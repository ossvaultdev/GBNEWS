using System.Security.Cryptography;
using System.Text;

namespace MCPSoftMaker.Core.Secure;

/// <summary>
/// A short, safe way to protect data. The common ciphers use the cryptography built into the platform, which is
/// vetted; nothing here needs an outside package. The post-quantum envelope joins the homemade <see cref="MlKem"/>
/// to AES-GCM, so a message stays secret even against a future quantum computer. Keys and secrets are random and
/// never written to a log.
/// </summary>
public static class Crypto
{
    private const int NonceSize = 12;   // 96 bits, as AES-GCM and ChaCha20-Poly1305 expect.
    private const int TagSize = 16;     // 128 bits.
    private const int KeySize = 32;     // 256 bits.

    // ---------------------------------------------------------------- symmetric ciphers (authenticated)

    /// <summary>A fresh 256-bit key for <see cref="Encrypt"/> or <see cref="EncryptChaCha20"/>.</summary>
    public static byte[] NewKey() => RandomNumberGenerator.GetBytes(KeySize);

    /// <summary>Encrypts and authenticates with AES-256-GCM. The nonce is random and kept at the front of the result.</summary>
    public static byte[] Encrypt(ReadOnlySpan<byte> data, byte[] key, ReadOnlySpan<byte> associated = default)
    {
        CheckKey(key);
        var nonce = RandomNumberGenerator.GetBytes(NonceSize);
        var cipher = new byte[data.Length];
        var tag = new byte[TagSize];
        using var aes = new AesGcm(key, TagSize);
        aes.Encrypt(nonce, data, cipher, tag, associated);
        return Join(nonce, tag, cipher);
    }

    /// <summary>Reverses <see cref="Encrypt"/>. Throws when the key is wrong or the data was changed.</summary>
    public static byte[] Decrypt(byte[] sealed_, byte[] key, ReadOnlySpan<byte> associated = default)
    {
        CheckKey(key);
        var (nonce, tag, cipher) = Split(sealed_);
        var data = new byte[cipher.Length];
        using var aes = new AesGcm(key, TagSize);
        aes.Decrypt(nonce, cipher, tag, data, associated);
        return data;
    }

    /// <summary>Encrypts and authenticates with ChaCha20-Poly1305 (the homemade one), the same shape of result as <see cref="Encrypt"/>.</summary>
    public static byte[] EncryptChaCha20(ReadOnlySpan<byte> data, byte[] key, ReadOnlySpan<byte> associated = default)
    {
        CheckKey(key);
        var nonce = RandomNumberGenerator.GetBytes(NonceSize);
        var (cipher, tag) = ChaChaPoly.Encrypt(key, nonce, data, associated);
        return Join(nonce, tag, cipher);
    }

    /// <summary>Reverses <see cref="EncryptChaCha20"/>.</summary>
    public static byte[] DecryptChaCha20(byte[] sealed_, byte[] key, ReadOnlySpan<byte> associated = default)
    {
        CheckKey(key);
        var (nonce, tag, cipher) = Split(sealed_);
        return ChaChaPoly.Decrypt(key, nonce, cipher, tag, associated);
    }

    // ---------------------------------------------------------------- passwords, hashes and codes

    /// <summary>Turns a password into a 256-bit key with PBKDF2-SHA-256. Keep the salt beside the data.</summary>
    public static byte[] KeyFromPassword(string password, byte[] salt, int iterations = 210_000) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, iterations, HashAlgorithmName.SHA256, KeySize);

    /// <summary>A fresh random salt for <see cref="KeyFromPassword"/>.</summary>
    public static byte[] NewSalt() => RandomNumberGenerator.GetBytes(16);

    /// <summary>SHA-256 of some data.</summary>
    public static byte[] Sha256(ReadOnlySpan<byte> data) => SHA256.HashData(data);

    /// <summary>SHA-512 of some data.</summary>
    public static byte[] Sha512(ReadOnlySpan<byte> data) => SHA512.HashData(data);

    /// <summary>A message authentication code with HMAC-SHA-256.</summary>
    public static byte[] Hmac(ReadOnlySpan<byte> data, byte[] key) => HMACSHA256.HashData(key, data);

    // ---------------------------------------------------------------- public-key cryptography

    /// <summary>Makes an RSA key pair. The public key encrypts; the private key decrypts.</summary>
    public static (byte[] PublicKey, byte[] PrivateKey) NewRsaKeyPair(int bits = 3072)
    {
        using var rsa = RSA.Create(bits);
        return (rsa.ExportSubjectPublicKeyInfo(), rsa.ExportPkcs8PrivateKey());
    }

    /// <summary>Encrypts a short secret (such as a key) with RSA-OAEP-SHA-256.</summary>
    public static byte[] RsaEncrypt(ReadOnlySpan<byte> data, byte[] publicKey)
    {
        using var rsa = RSA.Create();
        rsa.ImportSubjectPublicKeyInfo(publicKey, out _);
        return rsa.Encrypt(data.ToArray(), RSAEncryptionPadding.OaepSHA256);
    }

    /// <summary>Reverses <see cref="RsaEncrypt"/>.</summary>
    public static byte[] RsaDecrypt(byte[] data, byte[] privateKey)
    {
        using var rsa = RSA.Create();
        rsa.ImportPkcs8PrivateKey(privateKey, out _);
        return rsa.Decrypt(data, RSAEncryptionPadding.OaepSHA256);
    }

    /// <summary>Makes an elliptic-curve key pair (NIST P-256) for a shared secret or a signature.</summary>
    public static (byte[] PublicKey, byte[] PrivateKey) NewEcKeyPair()
    {
        using var ec = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
        return (ec.ExportSubjectPublicKeyInfo(), ec.ExportPkcs8PrivateKey());
    }

    /// <summary>The shared 256-bit key that two owners of EC key pairs agree on (ECDH), ready for <see cref="Encrypt"/>.</summary>
    public static byte[] EcSharedKey(byte[] myPrivateKey, byte[] theirPublicKey)
    {
        using var mine = ECDiffieHellman.Create();
        mine.ImportPkcs8PrivateKey(myPrivateKey, out _);
        using var theirs = ECDiffieHellman.Create();
        theirs.ImportSubjectPublicKeyInfo(theirPublicKey, out _);
        return mine.DeriveKeyFromHash(theirs.PublicKey, HashAlgorithmName.SHA256);
    }

    /// <summary>Makes an EC key pair for signatures (ECDSA, P-256).</summary>
    public static (byte[] PublicKey, byte[] PrivateKey) NewSignatureKeyPair()
    {
        using var ec = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        return (ec.ExportSubjectPublicKeyInfo(), ec.ExportPkcs8PrivateKey());
    }

    /// <summary>Signs data so a change can be detected and the author proven.</summary>
    public static byte[] Sign(ReadOnlySpan<byte> data, byte[] privateKey)
    {
        using var ec = ECDsa.Create();
        ec.ImportPkcs8PrivateKey(privateKey, out _);
        return ec.SignData(data.ToArray(), HashAlgorithmName.SHA256);
    }

    /// <summary>Checks a signature against the public key.</summary>
    public static bool Verify(ReadOnlySpan<byte> data, byte[] signature, byte[] publicKey)
    {
        using var ec = ECDsa.Create();
        ec.ImportSubjectPublicKeyInfo(publicKey, out _);
        return ec.VerifyData(data.ToArray(), signature, HashAlgorithmName.SHA256);
    }

    // ---------------------------------------------------------------- post-quantum envelope

    /// <summary>
    /// Protects data for the owner of an ML-KEM public key, safe against a quantum computer: a shared secret is
    /// encapsulated for the key and used, through HKDF, as an AES-256-GCM key. The result holds the ML-KEM
    /// ciphertext and the sealed data.
    /// </summary>
    public static byte[] SealPostQuantum(ReadOnlySpan<byte> data, byte[] mlKemPublicKey)
    {
        var (secret, kem) = MlKem.Encapsulate(mlKemPublicKey);
        var key = Derive(secret);
        var sealed_ = Encrypt(data, key);
        CryptographicOperations.ZeroMemory(secret);
        CryptographicOperations.ZeroMemory(key);
        return Join(kem, sealed_);
    }

    /// <summary>Reverses <see cref="SealPostQuantum"/> with the ML-KEM private key.</summary>
    public static byte[] OpenPostQuantum(byte[] sealed_, byte[] mlKemPrivateKey)
    {
        if (sealed_.Length < MlKem.CipherTextSize) throw new ArgumentException("The sealed data is too short.", nameof(sealed_));
        var kem = sealed_[..MlKem.CipherTextSize];
        var rest = sealed_[MlKem.CipherTextSize..];
        var secret = MlKem.Decapsulate(mlKemPrivateKey, kem);
        var key = Derive(secret);
        try
        {
            return Decrypt(rest, key);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(secret);
            CryptographicOperations.ZeroMemory(key);
        }
    }

    private static byte[] Derive(byte[] secret) =>
        HKDF.DeriveKey(HashAlgorithmName.SHA256, secret, KeySize, info: "MCPSoftMaker ML-KEM envelope"u8.ToArray());

    // ---------------------------------------------------------------- helpers

    private static void CheckKey(byte[] key)
    {
        if (key is not { Length: KeySize }) throw new ArgumentException($"The key must be {KeySize} bytes. Use NewKey or KeyFromPassword.", nameof(key));
    }

    private static byte[] Join(params byte[][] parts)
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

    private static (byte[] Nonce, byte[] Tag, byte[] Cipher) Split(byte[] sealed_)
    {
        if (sealed_.Length < NonceSize + TagSize) throw new ArgumentException("The sealed data is too short.", nameof(sealed_));
        var nonce = sealed_[..NonceSize];
        var tag = sealed_[NonceSize..(NonceSize + TagSize)];
        var cipher = sealed_[(NonceSize + TagSize)..];
        return (nonce, tag, cipher);
    }
}
