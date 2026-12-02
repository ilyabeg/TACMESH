using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Core.assets.cryptography
{
    /// <summary>
    /// Concrete key provider class to perform ECDH + HKDF to provide
    /// a strong encryption key.
    /// </summary>
    public class KeyProvider : IKeyProvider
    {
        // dependencies
        private readonly IKeyExchanger _keyExchanger;
        private readonly IKeyDerivation _keyDerivation;

        // constructor
        public KeyProvider(IKeyExchanger keyExchanger, IKeyDerivation keyDerivation)
        {
            _keyExchanger = keyExchanger;
            _keyDerivation = keyDerivation;
        }

        // --- interface methods ---

        public byte[] ProvideKey()
        {
            throw new NotImplementedException();
        }
    }
}
