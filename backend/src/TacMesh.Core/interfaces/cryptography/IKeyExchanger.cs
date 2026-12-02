namespace TacMesh.Core.interfaces.cryptography
{
    /// <summary>
    /// Key exchanger interface for exchanging keys between parties 
    /// and establishing a shared secret without transmitting it over
    /// the network or an early handshake.
    /// </summary>
    public interface IKeyExchanger
    {
        byte[] ExchangeKeys(byte[] privateKey, byte[] peerKey);
    }
}
