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
        public byte[] ExchangeKeys(byte[] pk1, byte[] pk2)
        {
            throw new NotImplementedException();
        }
    }
}
