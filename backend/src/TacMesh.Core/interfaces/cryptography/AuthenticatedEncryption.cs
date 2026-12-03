namespace TacMesh.Core.interfaces.cryptography
{
    /// <summary>
    /// Authenticated encryption class to hold AES 
    /// encryption data as an object.
    /// </summary>
    public class AuthenticatedEncryption
    {
        /// <summary>
        /// The additional Data used.
        /// </summary>
        public byte[]? AAD { get; private set; }

        /// <summary>
        /// The Number used Once/IV vector used to encrypt the data.
        /// </summary>
        public byte[] Nonce { get; private set; }

        /// <summary>
        /// The encrypted text.
        /// </summary>
        public byte[] Ciphertext { get; private set; }

        /// <summary>
        /// The authenication tag of the encrypted data.
        /// </summary>
        public byte[] AuthTag { get; private set; }

        // constructor
        public AuthenticatedEncryption(byte[] nonce, byte[] ciphertext, byte[] tag, byte[]? aad = null)
        {
            AAD = aad;
            Nonce = nonce;
            Ciphertext = ciphertext;
            AuthTag = tag;
        }
    }
}
