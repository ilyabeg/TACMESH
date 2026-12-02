using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Core.assets.cryptography
{
    /// <summary>
    /// AES-GCM cipher class to provide an authenticated symmetric 
    /// encryption for Data Packets on the network.
    /// </summary>
    public class AesGcmCipher : ICipher
    {
        public byte[] Encrypt(byte[] plaintext, byte[] key)
        {
            throw new NotImplementedException();
        }

        public byte[] Decrypt(byte[] ciphertext, byte[] key)
        {
            throw new NotImplementedException();
        }
    }
}
