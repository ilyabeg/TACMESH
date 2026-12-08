using System.Security.Cryptography;
using System.Text;
using TacMesh.Core.assets.cryptography;
using TacMesh.Core.interfaces;
using TacMesh.Core.interfaces.cryptography;
using TacMesh.Core.packet;
using TacMesh.Core.utils.serializers;

namespace TacMesh.Tests;

public class UnitTest1
{
    [Fact]
    public void Test_Diffie_Hellman()
    {
        // --- Arrange --- 
        IKeyExchanger ecdh = new EcdhKeyExchange();

        // alice secret
        KeyExchangePair keyPairAlice = ecdh.GenerateKeyPair();

        // bob secret
        KeyExchangePair keyPairBob = ecdh.GenerateKeyPair();

        // --- Act ---

        // alice shared secret
        byte[] aliceSecret = ecdh.ExchangeKeys(keyPairAlice.PrivateKey, keyPairBob.PublicKey);

        // bob shared secret
        byte[] bobSecret = ecdh.ExchangeKeys(keyPairBob.PrivateKey, keyPairAlice.PublicKey);

        // --- Assert ---
        Assert.Equal(aliceSecret, bobSecret);
    }

    [Fact]
    public void Test_HKDF_and_KeyProvider()
    {
        // --- Arrange --- 

        // ECDH
        IKeyExchanger ecdh = new EcdhKeyExchange();
        KeyExchangePair keyPairAlice = ecdh.GenerateKeyPair();
        KeyExchangePair keyPairBob = ecdh.GenerateKeyPair();

        // HKDF
        IKeyDerivation hkdf = new HkdfKeyDerivation(HashAlgorithmName.SHA256);
        int keyOutputLength = 32; // bytes

        // KeyProvider
        IKeyProvider keyProvider = new KeyProvider(ecdh, hkdf);

        // --- Act ---

        // scenario 1: same salt used --> same key derivation result
        //
        // compute key derivation on the alice ECDH result
        KeyProviderOutput aliceOkm1 = keyProvider.ProvideKey(keyPairAlice.PrivateKey, keyPairBob.PublicKey, keyOutputLength);

        // compute the same key with bob's ECDH result and the salt which was used by alice
        KeyProviderOutput bobOkm1 = keyProvider.ProvideKey(keyPairBob.PrivateKey, keyPairAlice.PublicKey, keyOutputLength, aliceOkm1.Salt);

        // scenario 2: different salts used --> different key derivation results
        //
        // compute key derivation on the alice ECDH result
        KeyProviderOutput aliceOkm2 = keyProvider.ProvideKey(keyPairAlice.PrivateKey, keyPairBob.PublicKey, keyOutputLength);

        // compute the same key with bob's ECDH result and no alicea salt
        KeyProviderOutput bobOkm2 = keyProvider.ProvideKey(keyPairBob.PrivateKey, keyPairAlice.PublicKey, keyOutputLength);

        // --- Assert ---

        // scenario 1: equal keys
        Assert.Equal(aliceOkm1.OutputKey, bobOkm1.OutputKey);

        // scenario 2: different keys
        Assert.NotEqual(aliceOkm2.OutputKey, bobOkm2.OutputKey);
    }

    [Fact]
    public void test_AES()
    {
        // --- Arrange ---

        // ECDH
        IKeyExchanger ecdh = new EcdhKeyExchange();
        KeyExchangePair keyPairAlice = ecdh.GenerateKeyPair();
        KeyExchangePair keyPairBob = ecdh.GenerateKeyPair();

        // HKDF
        IKeyDerivation hkdf = new HkdfKeyDerivation(HashAlgorithmName.SHA256);
        int keyOutputLength = 32; // bytes

        // KeyProvider
        IKeyProvider keyProvider = new KeyProvider(ecdh, hkdf);

        // Aes-Gcm
        IAuthenticatedCipher aes = new AesGcmCipher();

        // plaintext
        byte[] plaintext = Encoding.UTF8.GetBytes("This is the message to encrypt.");

        // --- Act ---

        // encrypt message as alice
        KeyProviderOutput aliceOkm = keyProvider.ProvideKey(keyPairAlice.PrivateKey, keyPairBob.PublicKey, keyOutputLength);
        AuthenticatedEncryption encryption = aes.Encrypt(plaintext, aliceOkm.OutputKey);

        // decrypt message as bob
        KeyProviderOutput bobOkm = keyProvider.ProvideKey(keyPairBob.PrivateKey, keyPairAlice.PublicKey, keyOutputLength, aliceOkm.Salt);
        byte[] decrypted_text = aes.Decrypt(encryption, bobOkm.OutputKey);

        // --- Assert ---
        Assert.Equal(plaintext, decrypted_text);
    }

    [Fact]
    public void test_malicious_AES()
    {
        // --- Arrange ---

        // ECDH
        IKeyExchanger ecdh = new EcdhKeyExchange();
        KeyExchangePair keyPairAlice = ecdh.GenerateKeyPair();
        KeyExchangePair keyPairBob = ecdh.GenerateKeyPair();

        // HKDF
        IKeyDerivation hkdf = new HkdfKeyDerivation(HashAlgorithmName.SHA256);
        int keyOutputLength = 32; // bytes

        // KeyProvider
        IKeyProvider keyProvider = new KeyProvider(ecdh, hkdf);

        // Aes-Gcm
        IAuthenticatedCipher aes = new AesGcmCipher();

        // plaintext
        byte[] plaintext = Encoding.UTF8.GetBytes("This is the message to encrypt.");

        // --- Act ---

        // scenario: change a single bit in the encryption and try to decrypt
        //
        // encrypt message as alice
        KeyProviderOutput aliceOkm = keyProvider.ProvideKey(keyPairAlice.PrivateKey, keyPairBob.PublicKey, keyOutputLength);
        AuthenticatedEncryption encryption = aes.Encrypt(plaintext, aliceOkm.OutputKey);

        // changed encryption
        byte[] maliciousCiphertext = (byte[])encryption.Ciphertext.Clone();
        maliciousCiphertext[0] ^= 0x01;

        AuthenticatedEncryption malicious_encryption = new AuthenticatedEncryption(
            encryption.Nonce, 
            maliciousCiphertext, 
            encryption.AuthTag
        );

        // decrypt the malicious message as bob
        KeyProviderOutput bobOkm = keyProvider.ProvideKey(keyPairBob.PrivateKey, keyPairAlice.PublicKey, keyOutputLength, aliceOkm.Salt);

        // --- Assert ---
        Assert.Throws<AuthenticationTagMismatchException>(() => aes.Decrypt(malicious_encryption, bobOkm.OutputKey));
    }

    [Fact]
    public void Test_ECDSA()
    {
        // --- Arrange ---
        IDigitalSigner ecdsa = new EcdsaDigitalSigner();
        DigitalSignatureKeys aliceKeys = ecdsa.GenerateKeys();
        DigitalSignatureKeys bobKeys = ecdsa.GenerateKeys();

        // create and serialize a real DataPacket
        PacketHeader header = new PacketHeader(PacketType.UserMessage, "alice", "bob", Guid.NewGuid());
        byte[] payload = Encoding.UTF8.GetBytes("This is the packet payload to sign.");
        DataPacket packet = new DataPacket(header, payload);

        IByteSerializer<DataPacket> serializer = new PacketSerializer();
        byte[] packetBytes = serializer.Serialize(packet);

        // --- Act ---

        // alice signs the serialized packet
        byte[] signature = ecdsa.Sign(packetBytes, aliceKeys.PrivateKey);

        // scenario 1: valid packet & alice's public key
        bool isValid = ecdsa.Verify(packetBytes, signature, aliceKeys.PublicKey);

        // scenario 2: tampered packet (single bit flipped)
        byte[] tamperedPacket = (byte[])packetBytes.Clone();
        tamperedPacket[0] ^= 0x01;
        bool isTamperedValid = ecdsa.Verify(tamperedPacket, signature, aliceKeys.PublicKey);

        // scenario 3: wrong public key (bob's instead of alice's)
        bool isWrongKeyValid = ecdsa.Verify(packetBytes, signature, bobKeys.PublicKey);

        // --- Assert ---
        Assert.True(isValid);
        Assert.False(isTamperedValid);
        Assert.False(isWrongKeyValid);
    }
}
