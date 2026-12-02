namespace TacMesh.Core.interfaces.cryptography
{
    /// <summary>
    /// Cipher interface for encryption and decryption of raw bytes data.
    /// </summary>
    public interface ICipher
    {
        byte[] Encrypt(byte[] plaintext, byte[] key);
        byte[] Decrypt(byte[] ciphertext, byte[] key);
    }
}
