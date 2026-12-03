namespace TacMesh.Core.interfaces.cryptography
{
    /// <summary>
    /// The key exchange pair.
    /// </summary>
    /// <param name="PrivateKey">the generated private key of the node</param>
    /// <param name="PublicKey">the generated public key of the node</param>
    public record KeyExchangePair(byte[] PrivateKey, byte[] PublicKey);

    /// <summary>
    /// Key exchanger interface for exchanging keys between parties 
    /// and establishing a shared secret without transmitting it over
    /// the network or an early handshake.
    /// </summary>
    public interface IKeyExchanger
    {
        KeyExchangePair GenerateKeyPair();
        byte[] ExchangeKeys(byte[] privateKey, byte[] peerKey);
    }
}
