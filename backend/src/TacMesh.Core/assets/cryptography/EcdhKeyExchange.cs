using System.Security.Cryptography;
using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Core.assets.cryptography
{
    /// <summary>
    /// Elliptic curve Diffie Hellman key exchange concrete class
    /// to supply a key exchange between two parties without having 
    /// an early handshake nor transmitting the shared secret over the network.
    /// </summary>
    public class EcdhKeyExchange : IKeyExchanger
    {
        /// <summary>
        /// Generates a private/public key pair for the ECDH key exchange 
        /// using the NIST P-256 curve.
        /// </summary>
        /// <returns>The private/public keys pair</returns>
        public KeyExchangePair GenerateKeyPair()
        {
            // create ecdh object reference with the NIST P-256 curve
            //
            using ECDiffieHellman ecdh = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);

            // convert to bytes the private key
            byte[] privateKey = ecdh.ExportPkcs8PrivateKey();

            // convert to bytes the public key
            byte[] publicKey = ecdh.ExportSubjectPublicKeyInfo();

            // return pair
            return new KeyExchangePair(privateKey, publicKey);
        }

        /// <summary>
        /// Generates a shared secret from the combination of the two provided keys.
        /// </summary>
        /// <param name="privateKey">The node's local private key</param>
        /// <param name="peerKey">The peer's remote public key</param>
        /// <returns>The generated raw secret bytes</returns>
        public byte[] ExchangeKeys(byte[] privateKey, byte[] peerKey)
        {
            // import the private key bytes
            //
            using ECDiffieHellman privateKeyEcdh = ECDiffieHellman.Create();
            privateKeyEcdh.ImportPkcs8PrivateKey(privateKey, out _);

            // import the peer's public key bytes
            //
            using ECDiffieHellman peerKeyEcdh = ECDiffieHellman.Create();
            peerKeyEcdh.ImportSubjectPublicKeyInfo(peerKey, out _);

            // NOTE: two separate instances of ECDiffieHellman required because
            // each object instance contains internal key pair values which are
            // related to each other (importing another key overwrites the existing one).

            // generate the shared secret raw material
            //
            return privateKeyEcdh.DeriveRawSecretAgreement(peerKeyEcdh.PublicKey);
        }        
    }
}
