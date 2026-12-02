namespace TacMesh.Core.interfaces.cryptography
{
    /// <summary>
    /// Key derivation interface for deriving keys from input data.
    /// </summary>
    public interface IKeyDerivation
    {
        byte[] DeriveKey(byte[] ikm, int outputLength, byte[]? salt = null, byte[]? info = null);
    }
}
