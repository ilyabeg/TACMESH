namespace TacMesh.Core.interfaces.cryptography
{
    /// <summary>
    /// The output result of the Key Provider
    /// </summary>
    /// <param name="OutputKey">The output encryption key</param>
    /// <param name="Salt">The generated salt which was used to create the encryption key</param>
    public record KeyProviderOutput(byte[] OutputKey, byte[] Salt);

    /// <summary>
    /// Key provider interface to provide message encryption keys.
    /// </summary>
    public interface IKeyProvider
    {
        KeyProviderOutput ProvideKey(byte[] privateKey, byte[] remoteKey, int outputLength, byte[]? salt = null);
    }
}
