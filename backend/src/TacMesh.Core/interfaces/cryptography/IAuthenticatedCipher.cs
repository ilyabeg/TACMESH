namespace TacMesh.Core.interfaces.cryptography
{
    /// <summary>
    /// Cipher interface for encryption/decryption of an Authenticated Encryption.
    /// </summary>
    public interface IAuthenticatedCipher
    {
        AuthenticatedEncryption Encrypt(byte[] plaintext, byte[] key, byte[]? associatedData = null);
        byte[] Decrypt(AuthenticatedEncryption encryption, byte[] key, byte[]? associatedData = null);
    }
}
