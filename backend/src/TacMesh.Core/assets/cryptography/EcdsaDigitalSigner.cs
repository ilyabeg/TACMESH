using System.Security.Cryptography;
using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Core.assets.cryptography
{
    /// <summary>
    /// Elliptic curve Digital Signature Algorithm (ECDSA) digital signer class
    /// to provide a way to create and verify digital signatures for messages on the net.
    /// </summary>
    public class EcdsaDigitalSigner : IDigitalSigner
    {
        /// <summary>
        /// Generates a private/public key pair used for a signature
        /// using the nist P-256 curve
        /// </summary>
        /// <returns>The private/public key pair</returns>
        public DigitalSignatureKeys GenerateKeys()
        {
            // create ECDSA instance on nist p-256 curve.
            //
            using ECDsa ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);

            // export generated keys
            //
            byte[] privateKey = ecdsa.ExportPkcs8PrivateKey();
            byte[] publicKey = ecdsa.ExportSubjectPublicKeyInfo();

            return new DigitalSignatureKeys(privateKey, publicKey);
        }

        /// <summary>
        /// Computes a digital signature for the provided payload.
        /// </summary>
        /// <param name="payload">The payload to sign</param>
        /// <param name="privateKey">The private key to use for signing</param>
        /// <returns>Byte array containing the digital signature of the payload</returns>
        public byte[] Sign(byte[] payload, byte[] privateKey)
        {
            // create ECDSA default instance and import
            // the private key into the ECDSA instance
            //
            using ECDsa ecdsa = ECDsa.Create();
            ecdsa.ImportPkcs8PrivateKey(privateKey, out _);

            // sign the payload and return the signature (64 bytes because using nist p-256)
            //
            return ecdsa.SignData(payload, HashAlgorithmName.SHA256);
        }

        /// <summary>
        /// Verifies a digital signature for the provided payload.
        /// </summary>
        /// <param name="payload">The payload to verify</param>
        /// <param name="signature">The digital signature to verify</param>
        /// <param name="publicKey">The public key to use for verification</param>
        /// <returns>True if the signature is valid, false otherwise</returns>
        public bool Verify(byte[] payload, byte[] signature, byte[] publicKey)
        {
            // create ECDSA default instance and import the public key into the ECDSA instance
            //
            using ECDsa ecdsa = ECDsa.Create();
            ecdsa.ImportSubjectPublicKeyInfo(publicKey, out _);

            // verify the signature against the payload
            //
            return ecdsa.VerifyData(payload, signature, HashAlgorithmName.SHA256);
        }
    }
}
