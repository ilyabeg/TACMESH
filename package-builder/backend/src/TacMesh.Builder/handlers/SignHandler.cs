using System.Text.Json.Nodes;
using TacMesh.Builder.interfaces;
using TacMesh.Builder.photino_ipc;
using TacMesh.Core.assets.cryptography;
using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Builder.handlers;

/// <summary>
/// Concrete handler class to handle 
/// mission package signing
/// </summary>
public class SignHandler : IHandler
{
    /// <summary>
    /// ECDSA signer object which is used to sign the Mission Package 
    /// </summary>
    private readonly EcdsaDigitalSigner _ecdsa;

    // constructor
    public SignHandler()
    {
        _ecdsa = new EcdsaDigitalSigner();
    }

    /// <summary>
    /// Handles signing the Mission Package
    /// </summary>
    /// <param name="payload">The provided IPC message payload</param>
    /// <returns>
    /// The Mission Package signature and public key 
    /// which was used to sign the Package
    /// </returns>
    public IpcMessage Handle(JsonObject? payload)
    {
        DigitalSignatureKeys signingKeys = _ecdsa.GenerateKeys();

        // to do ...

        return new IpcMessage(IpcType.Response, IpcCommand.SignPkg, null);
    }
}
