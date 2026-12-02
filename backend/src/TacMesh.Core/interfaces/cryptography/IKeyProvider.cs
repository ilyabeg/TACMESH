namespace TacMesh.Core.interfaces.cryptography
{
    /// <summary>
    /// Key provider interface to provide message encryption keys.
    /// </summary>
    public interface IKeyProvider
    {
        byte[] ProvideKey();
    }
}
