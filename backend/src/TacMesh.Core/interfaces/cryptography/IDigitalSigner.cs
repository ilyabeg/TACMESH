namespace TacMesh.Core.interfaces.cryptography
{
    /// <summary>
    /// Digital signer interface for signing and verifying raw bytes data.
    /// </summary>
    public interface IDigitalSigner
    {
        byte[] Sign(byte[] payload);
        bool Verify(byte[] payload, byte[] signature);
    }
}
