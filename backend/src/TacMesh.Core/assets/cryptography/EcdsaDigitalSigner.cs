using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Core.assets.cryptography
{
    /// <summary>
    /// Elliptic curve Digital Signature Algorithm (ECDSA) digital signer class
    /// to provide a way to create and verify digital signatures for messages on the net.
    /// </summary>
    public class EcdsaDigitalSigner : IDigitalSigner
    {
        public byte[] Sign(byte[] payload)
        {
            throw new NotImplementedException();
        }

        public bool Verify(byte[] payload, byte[] signature)
        {
            throw new NotImplementedException();
        }
    }
}
