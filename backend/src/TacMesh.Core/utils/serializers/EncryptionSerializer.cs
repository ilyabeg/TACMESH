using TacMesh.Core.assets.cryptography;
using TacMesh.Core.interfaces;
using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Core.utils.serializers
{
    /// <summary>
    /// Encryption serializer to serialize/deserialize the provided
    /// Authenticated encryption to/from raw bytes.
    /// </summary>
    public class EncryptionSerializer : IByteSerializer<AuthenticatedEncryption>
    {
        /// <summary>
        /// Serializes the Authenticated Encryption input into 1 raw byte array.
        /// </summary>
        /// <param name="input">The Authenticated Encryption object reference input</param>
        /// <returns>The serialized Authenticated Encryption as a single byte array</returns>
        public byte[] Serialize(AuthenticatedEncryption input)
        {
            // concat between all the byte arrays
            //
            return [.. input.Nonce, .. input.Ciphertext, .. input.AuthTag];
        }

        /// <summary>
        /// Deserializes the raw byte array into an Authenticated Encryption object
        /// </summary>
        /// <param name="input">The serialized Authenticated Encryption byte array</param>
        /// <returns>The deserialized Authenticated Encryption object reference</returns>
        public AuthenticatedEncryption Deserialize(byte[] input)
        {
            // determine all byte array sizes
            //
            int nonceSize = AesGcmCipher.NonceSize;
            int tagSize = AesGcmCipher.TagSize;

            if (input.Length < nonceSize + tagSize)
                throw new ArgumentException("[ENCRYPTION SERIALIZER] Error! Input array too short.");

            int ciphertextSize = input.Length - (nonceSize + tagSize);

            // byte reader to read the raw data easily
            //
            ByteReader byteReader = new ByteReader(input);

            // read all fields in order
            //
            byte[] nonce = byteReader.Read(nonceSize);
            byte[] ciphertext = byteReader.Read(ciphertextSize);
            byte[] tag = byteReader.Read(tagSize);

            // re-build the Authenticated Encryption
            return new AuthenticatedEncryption(nonce, ciphertext, tag);
        }
    }
}
