using System.Security.Cryptography;
using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Core.assets.cryptography
{
    /// <summary>
    /// HMAC-based Key Derivation Function (HKDF) key derivation class
    /// to provide a way to derive keys from a master secret.
    /// </summary>
    public class HkdfKeyDerivation : IKeyDerivation
    {
        /// <summary>
        /// The chosen hash algorithm to use for the key derivation
        /// </summary>
        private readonly HashAlgorithmName _hashAlgorithm;        

        // constructor
        public HkdfKeyDerivation(HashAlgorithmName hashAlgorithmName)
        {
            _hashAlgorithm = hashAlgorithmName;
        }

        /// <summary>
        /// Derives a key using the provided hash algortihm in the constructor
        /// </summary>
        /// <param name="ikm">The input key material</param>
        /// <param name="outputLength">The derivation output length</param>
        /// <param name="salt">The optional salt value (a non-secret random value)</param>
        /// <param name="info">The optional context and application specific information</param>
        /// <returns>The output keying material</returns>
        public byte[] DeriveKey(byte[] ikm, int outputLength, byte[]? salt = null, byte[]? info = null)
        {
            return HKDF.DeriveKey(_hashAlgorithm, ikm, outputLength, salt, info);
        }
    }
}
