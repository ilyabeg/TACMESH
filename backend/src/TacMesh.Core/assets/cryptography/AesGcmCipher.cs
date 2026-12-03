using System.Security.Cryptography;
using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Core.assets.cryptography
{
    /// <summary>
    /// AES-GCM cipher class to provide an authenticated symmetric 
    /// encryption for Data Packets on the network.
    /// </summary>
    public class AesGcmCipher : IAuthenticatedCipher
    {
        // constants
        public static readonly int TagSize = AesGcm.TagByteSizes.MaxSize; // 16 bytes tag
        public static readonly int NonceSize = AesGcm.NonceByteSizes.MaxSize; // 12 bytes nonce

        /// <summary>
        /// Encryption function to encrypt the plaintext using AES-GCM with
        /// the provided key.
        /// </summary>
        /// <param name="plaintext">The plain text to encrypt</param>
        /// <param name="key">The provided encryption key</param>
        /// <param name="associatedData">Optional additional information data</param>
        /// <returns>An Authenticated Encryption object reference containing the encryption data</returns>
        public AuthenticatedEncryption Encrypt(byte[] plaintext, byte[] key, byte[]? associatedData = null)
        {
            // create byte arrays to hold the ciphertext, tag and nonce
            //
            byte[] ciphertext = new byte[plaintext.Length];
            byte[] tag = new byte[TagSize];

            // generate a pseudo random number used once for encryption.
            // Note: generating a random nonce each time is completely 
            // safe because Double Ratchet rolls a new key for every message,
            // meaning a pair of (Nonce + Key) will not occur twice.
            //
            byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);

            // initiate AES instance with the provided key
            //
            using AesGcm aes = new AesGcm(key, TagSize);

            // encrypt plaintext (Encrypt() automatically populates ciphertext and tag)
            //
            aes.Encrypt(nonce, plaintext, ciphertext, tag, associatedData);

            return new AuthenticatedEncryption(nonce, ciphertext, tag);
        }

        /// <summary>
        /// Decryption function to decrypt the encryption using AES-GCM with
        /// the provided key.
        /// </summary>
        /// <param name="encryption">Authenticated Encryption object reference containing the encryption data</param>
        /// <param name="key">The provided key to decrypt the encryption with</param>
        /// <param name="associatedData">Optional additional information data</param>
        /// <returns>The decrypted plain text</returns>
        public byte[] Decrypt(AuthenticatedEncryption encryption, byte[] key, byte[]? associatedData = null)
        {
            // create byte arrays to hold the plaintext
            //
            byte[] plaintext = new byte[encryption.Ciphertext.Length];

            // initiate AES instance with the provided key
            //
            using AesGcm aes = new AesGcm(key, TagSize);

            // decrypt encryption
            //
            aes.Decrypt(encryption.Nonce, encryption.Ciphertext, encryption.AuthTag, plaintext, associatedData);

            return plaintext;
        }
    }
}
