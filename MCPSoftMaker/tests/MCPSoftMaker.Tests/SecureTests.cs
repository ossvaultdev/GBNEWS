using System.Security.Cryptography;
using System.Text;
using MCPSoftMaker.Core;
using MCPSoftMaker.Core.Secure;

namespace MCPSoftMaker.Tests;

public sealed class SecureTests
{
    // ---------------------------------------------------------------- Keccak

    [Fact]
    public void Sha3_matches_the_known_answers()
    {
        // Empty input, from the FIPS 202 test vectors.
        Assert.Equal("a7ffc6f8bf1ed76651c14756a061d662f580ff4de43b49fa82d80a4b80f8434a", Hex(Keccak.Sha3_256([])));
        Assert.Equal("a69f73cca23a9ac5c8b567dc185a756e97c982164fe25859e0d1dcc1475c80a615b2123af1f5f94c11e3e9402c3ac558f500199d95b6d3e301758586281dcd26", Hex(Keccak.Sha3_512([])));
        // "abc", from the FIPS 202 test vectors.
        Assert.Equal("3a985da74fe225b2045c172d6bd390bd855f086e3e9d525b46bfe24511431532", Hex(Keccak.Sha3_256(Encoding.ASCII.GetBytes("abc"))));
    }

    [Fact]
    public void Shake_matches_the_known_answers()
    {
        // SHAKE-128 and SHAKE-256 of the empty input, first bytes, from the FIPS 202 test vectors.
        Assert.Equal("7f9c2ba4e88f827d616045507605853e", Hex(Keccak.Shake128([], 16)));
        Assert.Equal("46b9dd2b0ba88d13233b3feb743eeb243fcd52ea62b81b82b50c27646ed5762f", Hex(Keccak.Shake256([], 32)));
    }

    // ---------------------------------------------------------------- ML-KEM

    [Fact]
    public void MlKem_encapsulation_and_decapsulation_agree()
    {
        for (var i = 0; i < 20; i++)
        {
            var (publicKey, privateKey) = MlKem.GenerateKeyPair();
            Assert.Equal(MlKem.PublicKeySize, publicKey.Length);
            Assert.Equal(MlKem.PrivateKeySize, privateKey.Length);

            var (secret, cipher) = MlKem.Encapsulate(publicKey);
            Assert.Equal(MlKem.SharedSecretSize, secret.Length);
            Assert.Equal(MlKem.CipherTextSize, cipher.Length);

            var opened = MlKem.Decapsulate(privateKey, cipher);
            Assert.Equal(secret, opened);
        }
    }

    [Fact]
    public void MlKem_rejects_a_changed_ciphertext_with_a_different_secret()
    {
        var (publicKey, privateKey) = MlKem.GenerateKeyPair();
        var (secret, cipher) = MlKem.Encapsulate(publicKey);
        cipher[0] ^= 0xFF;
        var wrong = MlKem.Decapsulate(privateKey, cipher);
        Assert.Equal(MlKem.SharedSecretSize, wrong.Length);
        Assert.NotEqual(secret, wrong);
    }

    [Fact]
    public void MlKem_is_deterministic_for_a_given_seed()
    {
        var d = new byte[32];
        var z = new byte[32];
        for (var i = 0; i < 32; i++) { d[i] = (byte)i; z[i] = (byte)(255 - i); }

        var (publicA, privateA) = MlKem.KeyGenInternal(d, z);
        var (publicB, privateB) = MlKem.KeyGenInternal(d, z);
        Assert.Equal(publicA, publicB);
        Assert.Equal(privateA, privateB);

        var message = new byte[32];
        for (var i = 0; i < 32; i++) message[i] = (byte)(i * 7);
        var (secret1, cipher1) = MlKem.EncapsulateInternal(publicA, message);
        var (secret2, cipher2) = MlKem.EncapsulateInternal(publicA, message);
        Assert.Equal(cipher1, cipher2);
        Assert.Equal(secret1, secret2);
        Assert.Equal(secret1, MlKem.Decapsulate(privateA, cipher1));
    }

    // ---------------------------------------------------------------- the ciphers

    [Fact]
    public void Aes_gcm_round_trip()
    {
        var key = Crypto.NewKey();
        var data = Encoding.UTF8.GetBytes("The quick brown fox.");
        var sealed_ = Crypto.Encrypt(data, key);
        Assert.Equal(data, Crypto.Decrypt(sealed_, key));
        sealed_[^1] ^= 1;
        Assert.ThrowsAny<CryptographicException>(() => Crypto.Decrypt(sealed_, key));
    }

    [Fact]
    public void ChaCha20_round_trip()
    {
        var key = Crypto.NewKey();
        var data = RandomNumberGenerator.GetBytes(500);
        Assert.Equal(data, Crypto.DecryptChaCha20(Crypto.EncryptChaCha20(data, key), key));
    }

    [Fact]
    public void ChaCha20_poly1305_matches_the_rfc_8439_test_vector()
    {
        var key = Convert.FromHexString("808182838485868788898a8b8c8d8e8f909192939495969798999a9b9c9d9e9f");
        var nonce = Convert.FromHexString("070000004041424344454647");
        var aad = Convert.FromHexString("50515253c0c1c2c3c4c5c6c7");
        var plaintext = Encoding.ASCII.GetBytes("Ladies and Gentlemen of the class of '99: If I could offer you only one tip for the future, sunscreen would be it.");

        var (cipher, tag) = ChaChaPoly.Encrypt(key, nonce, plaintext, aad);
        Assert.Equal(
            "d31a8d34648e60db7b86afbc53ef7ec2a4aded51296e08fea9e2b5a736ee62d6" +
            "3dbea45e8ca9671282fafb69da92728b1a71de0a9e060b2905d6a5b67ecd3b36" +
            "92ddbd7f2d778b8c9803aee328091b58fab324e4fad675945585808b4831d7bc" +
            "3ff4def08e4b7a9de576d26586cec64b6116", Hex(cipher));
        Assert.Equal("1ae10b594f09e26a7e902ecbd0600691", Hex(tag));
        Assert.Equal(plaintext, ChaChaPoly.Decrypt(key, nonce, cipher, tag, aad));
    }

    [Fact]
    public void Password_key_is_stable_and_salted()
    {
        var salt = Crypto.NewSalt();
        var a = Crypto.KeyFromPassword("correct horse", salt);
        var b = Crypto.KeyFromPassword("correct horse", salt);
        var c = Crypto.KeyFromPassword("correct horse", Crypto.NewSalt());
        Assert.Equal(a, b);
        Assert.NotEqual(a, c);
    }

    [Fact]
    public void Rsa_round_trip()
    {
        var (publicKey, privateKey) = Crypto.NewRsaKeyPair(2048);
        var data = Encoding.UTF8.GetBytes("a short secret");
        Assert.Equal(data, Crypto.RsaDecrypt(Crypto.RsaEncrypt(data, publicKey), privateKey));
    }

    [Fact]
    public void Ec_shared_key_agrees_between_two_parties()
    {
        var (publicA, privateA) = Crypto.NewEcKeyPair();
        var (publicB, privateB) = Crypto.NewEcKeyPair();
        Assert.Equal(Crypto.EcSharedKey(privateA, publicB), Crypto.EcSharedKey(privateB, publicA));
    }

    [Fact]
    public void Signature_is_accepted_and_a_change_is_caught()
    {
        var (publicKey, privateKey) = Crypto.NewSignatureKeyPair();
        var data = Encoding.UTF8.GetBytes("sign me");
        var signature = Crypto.Sign(data, privateKey);
        Assert.True(Crypto.Verify(data, signature, publicKey));
        Assert.False(Crypto.Verify(Encoding.UTF8.GetBytes("sign ME"), signature, publicKey));
    }

    [Fact]
    public void Post_quantum_envelope_round_trip()
    {
        var (publicKey, privateKey) = MlKem.GenerateKeyPair();
        var data = RandomNumberGenerator.GetBytes(1234);
        var sealed_ = Crypto.SealPostQuantum(data, publicKey);
        Assert.Equal(data, Crypto.OpenPostQuantum(sealed_, privateKey));

        var (otherPublic, otherPrivate) = MlKem.GenerateKeyPair();
        _ = otherPublic;
        Assert.ThrowsAny<CryptographicException>(() => Crypto.OpenPostQuantum(sealed_, otherPrivate));
    }

    // ---------------------------------------------------------------- the obfuscator

    private static readonly byte[] ObfuscatorKey = RandomNumberGenerator.GetBytes(32);

    [Fact]
    public void Obfuscator_hides_a_plain_string_so_it_decodes_back()
    {
        var (source, hidden) = Obfuscator.HideStrings("var message = \"Hello, world\";", "App.Security", ObfuscatorKey);
        Assert.Equal(1, hidden);
        Assert.Contains("global::App.Security.Protection.Hidden(\"", source);
        Assert.DoesNotContain("\"Hello, world\"", source);
        Assert.Equal("Hello, world", DecodeHidden(source));
    }

    [Fact]
    public void Obfuscator_leaves_the_unsafe_places_alone()
    {
        const string code = """"
            const string Keep1 = "keep1";
            [Obsolete("keep2")]
            void M(string s)
            {
                switch (s) { case "keep3": break; }
                var hide = "hideme";
                var interpolated = $"x{s}y";
                var verbatim = @"keep4";
                var raw = """keep5""";
            }
            """";
        var (source, hidden) = Obfuscator.HideStrings(code, "App.Security", ObfuscatorKey);
        Assert.Equal(1, hidden);
        Assert.Equal("hideme", DecodeHidden(source));
        foreach (var kept in new[] { "\"keep1\"", "\"keep2\"", "\"keep3\"", "@\"keep4\"", "\"\"\"keep5\"\"\"", "$\"x{s}y\"" })
            Assert.Contains(kept, source);
        Assert.DoesNotContain("\"hideme\"", source);
    }

    [Fact]
    public void Obfuscator_keeps_a_string_inside_a_comment()
    {
        var (source, hidden) = Obfuscator.HideStrings("// the word \"secret\" stays\nvar x = 1;", "App.Security", ObfuscatorKey);
        Assert.Equal(0, hidden);
        Assert.Contains("\"secret\"", source);
    }

    private string DecodeHidden(string source)
    {
        var marker = "Protection.Hidden(\"";
        var start = source.IndexOf(marker, StringComparison.Ordinal) + marker.Length;
        var end = source.IndexOf('"', start);
        var data = Convert.FromBase64String(source[start..end]);
        var result = new byte[data.Length];
        for (var i = 0; i < data.Length; i++) result[i] = (byte)(data[i] ^ ObfuscatorKey[i % ObfuscatorKey.Length]);
        return Encoding.UTF8.GetString(result);
    }

    private static string Hex(byte[] bytes) => Convert.ToHexStringLower(bytes);
}
