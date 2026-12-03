using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Core.assets.cryptography
{
    /// <summary>
    /// Crypto class for cryptography-related services.
    /// </summary>
    public class Crypto
    {
        // dependencies
        private readonly IKeyProvider _keyProvider;
        private readonly IAuthenticatedCipher _cipher;
        private readonly IDigitalSigner _digitalSigner;

        // constant encryption key size in bytes
        public const int EncryptionKeySize = 32; // 256 bits

        // constructor
        public Crypto(IKeyProvider keyProvider, IAuthenticatedCipher cipher, IDigitalSigner digitalSigner)
        {
            _keyProvider = keyProvider;
            _cipher = cipher;
            _digitalSigner = digitalSigner;
        }

        // --- methods ---

        public byte[] EncryptAndSign(byte[] plaintext)
        {
            throw new NotImplementedException();
        }

        public byte[] AuthenticateAndDecrypt(byte[] ciphertext)
        {
            throw new NotImplementedException();
        }
    }
}
