using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Core.assets.cryptography
{
    /// <summary>
    /// HMAC-based Key Derivation Function (HKDF) key derivation class
    /// to provide a way to derive keys from a master secret.
    /// </summary>
    public class HkdfKeyDerivation : IKeyDerivation
    {
        public byte[] DeriveKey(byte[] ikm, int outputLength, byte[]? salt = null, byte[]? info = null)
        {
            throw new NotImplementedException();
        }
    }
}
