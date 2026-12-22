using System.Text.Json.Nodes;
using TacMesh.Builder.interfaces;
using TacMesh.Builder.photino_ipc;
using TacMesh.Core.assets.cryptography;
using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Builder.handlers;

/// <summary>
/// Concrete handler for handling user security keys IPC commands
/// </summary>
public class KeyHandler : IHandler
{
    private readonly EcdhKeyExchange _ecdh;
    private readonly EcdsaDigitalSigner _ecdsa;

    // constructor
    public KeyHandler()
    {
        _ecdh = new EcdhKeyExchange();
        _ecdsa = new EcdsaDigitalSigner();
    }

    /// <summary>
    /// Handles key issuing for the user 
    /// </summary>
    /// <param name="payload">The provided IPC message payload</param>
    /// <returns>The public ECDH & ECDSA keys</returns>
    public IpcMessage Handle(JsonObject? payload)
    {
        KeyExchangePair ecdhKeyPair = _ecdh.GenerateKeyPair();
        DigitalSignatureKeys ecdsaKeyPair = _ecdsa.GenerateKeys();

        // to do ...

        return new IpcMessage(IpcType.Response, IpcCommand.IssueUserKeys, null);
    }
}
