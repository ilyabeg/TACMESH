namespace TacMesh.Core.interfaces.cryptography
{
    /// <summary>
    /// The digital signature's private/public keys pair used for signing
    /// </summary>
    public record DigitalSignatureKeys(byte[] PrivateKey, byte[] PublicKey);

    /// <summary>
    /// Digital signer interface for signing and verifying raw bytes data.
    /// </summary>
    public interface IDigitalSigner
    {
        DigitalSignatureKeys GenerateKeys();
        byte[] Sign(byte[] payload, byte[] privateKey);
        bool Verify(byte[] payload, byte[] signature, byte[] publicKey);
    }
}
