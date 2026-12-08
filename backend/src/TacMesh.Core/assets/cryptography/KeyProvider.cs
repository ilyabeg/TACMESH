using System.Security.Cryptography;
using System.Text;
using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Core.assets.cryptography
{
    /// <summary>
    /// Concrete key provider class to perform ECDH + HKDF to provide
    /// a strong encryption key.
    /// </summary>
    public class KeyProvider : IKeyProvider
    {
        // dependencies
        private readonly IKeyExchanger _keyExchanger;
        private readonly IKeyDerivation _keyDerivation;

        /// <summary>
        /// Constant info bytes used for the key derivation info
        /// </summary>
        private static readonly byte[] InfoBytes = Encoding.UTF8.GetBytes("TacMesh-HKDF-AES-Key-V1");

        /// <summary>
        /// Standard salt size should be as the the output length of 
        /// the hash function. using SHA-256, output size = 32 bytes
        /// </summary>
        private const int SaltSize = 32; // bytes (256 bits)

        // constructor
        public KeyProvider(IKeyExchanger keyExchanger, IKeyDerivation keyDerivation)
        {
            _keyExchanger = keyExchanger;
            _keyDerivation = keyDerivation;
        }

        // --- interface methods ---

        /// <summary>
        /// Provides an encryption key ready to be used, based on the provided
        /// private and public keys pair.
        /// </summary>
        /// <param name="privateKey">The node's local private key</param>
        /// <param name="remoteKey">The peer's remote public key</param>
        /// <param name="outputLength">The key's requested output length in bytes</param>
        /// <param name="salt">Optional salt param used to provide the same key used with 
        /// the exact salt, if unprovided the output key material will be a completely new
        /// generated key with a random generated salt.</param>
        /// <returns>The output key material with the salt which was used to create it</returns>
        public KeyProviderOutput ProvideKey(byte[] privateKey, byte[] remoteKey, int outputLength, byte[]? salt = null)
        {
            // perform ECDH on the node's private key and the 
            // peer's remote public key
            //
            byte[] keyMaterial = _keyExchanger.ExchangeKeys(privateKey, remoteKey);
            try
            {
                // generate a pseudo random byte array salt for this
                // specific message key, if the provided salt is null
                //
                salt = salt ?? RandomNumberGenerator.GetBytes(SaltSize);

                // derive an output key from HKDF on the key material
                //
                byte[] outputKey = _keyDerivation.DeriveKey(keyMaterial, outputLength, salt, InfoBytes);
                return new KeyProviderOutput(outputKey, salt);
            }
            finally
            {
                // clear the diffie hellman key data from memory
                // NOTE: using CryptographicOperations.ZeroMemory to
                // ensure compiler doesn't skip this line because of
                // Dead Store Elimination
                //
                CryptographicOperations.ZeroMemory(keyMaterial);
            }
        }
    }
}
