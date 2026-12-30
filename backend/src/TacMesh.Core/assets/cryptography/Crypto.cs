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

        public byte[] Encrypt(byte[] plaintext, string remoteId)
        {
            throw new NotImplementedException();
        }

        public byte[] Decrypt(byte[] ciphertext, string remoteId)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Signs the provided data and returns the signature
        /// </summary>
        /// <param name="data">The provided data to sign</param>
        /// <returns>The signature of the data</returns>
        public byte[] Sign(byte[] data) => _digitalSigner.Sign(data, _localPrivateKeys.PrivateEcdsa);

        /// <summary>
        /// Verifies provided data using the remote user's ID
        /// </summary>
        /// <param name="data">The data to verify against the remote user's key</param>
        /// <param name="remoteId">The remote user's identifier</param>
        /// <returns>True if the data is valid or False otherwise</returns>
        public bool Verify(byte[] data, byte[] signature, string remoteId)
        {
            // verify using user's public key from mission package
            //
            if (_users.TryGetValue(remoteId, out ForceUser? user))
            {
                byte[] remoteKey = user.EcdsaKey;
                return _digitalSigner.Verify(data, signature, remoteKey);
            }
            Console.WriteLine($"[Crypto] Could'nt find user {remoteId} for signature verification.");
            return false;
        }
    }
}
