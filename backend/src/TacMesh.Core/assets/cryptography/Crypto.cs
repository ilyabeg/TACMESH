using TacMesh.Core.assets.mission_package;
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
        private readonly Dictionary<string, ForceUser> _users;
        private readonly PrivateUserKeys _localPrivateKeys;

        // constant encryption key size in bytes
        public const int EncryptionKeySize = 32; // 256 bits

        // constructor
        public Crypto(IKeyProvider keyProvider, IAuthenticatedCipher cipher, IDigitalSigner digitalSigner, Dictionary<string, ForceUser> users, PrivateUserKeys localPrivateKeys)
        {
            _keyProvider = keyProvider;
            _cipher = cipher;
            _digitalSigner = digitalSigner;
            _users = users;
            _localPrivateKeys = localPrivateKeys;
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
