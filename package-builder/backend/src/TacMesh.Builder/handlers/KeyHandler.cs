using System.Text.Json.Nodes;
using TacMesh.Builder.database;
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

    // Builder database to save data on disk
    private readonly PackageBuilderDatabase _database;

    // constructor
    public KeyHandler(PackageBuilderDatabase database)
    {
        _ecdh = new EcdhKeyExchange();
        _ecdsa = new EcdsaDigitalSigner();
        _database = database;
    }

    /// <summary>
    /// Handles key issuing for the user 
    /// </summary>
    /// <param name="payload">The provided IPC message payload</param>
    /// <returns>The public ECDH & ECDSA keys</returns>
    public IpcMessage Handle(JsonObject? payload)
    {
        // read the user's id before issuing him keys
        //
        string? userId = payload?["userId"]?.GetValue<string>()
            ?? throw new ArgumentException("[Key Handler] Expected user id but got none.");

        // generate public keys
        //
        KeyExchangePair ecdhKeyPair = _ecdh.GenerateKeyPair();
        DigitalSignatureKeys ecdsaKeyPair = _ecdsa.GenerateKeys();

        // to do: save to database ...

        // create the response IPC messages
        //
        IpcMessage response = new IpcMessage(
            IpcType.Response,
            IpcCommand.IssueUserKeys,
            new JsonObject()
            {
                ["userId"] = userId,
                // convert the byte[] keys into string. 
                // ToString() or Encoding.GetString(byte[]) breaks because
                // of the cryptography keys
                //
                ["ecdhPublicKey"] = Convert.ToBase64String(ecdhKeyPair.PublicKey),
                ["ecdsaPublicKey"] = Convert.ToBase64String(ecdsaKeyPair.PublicKey),
            }
        );
        return response;
    }
}
