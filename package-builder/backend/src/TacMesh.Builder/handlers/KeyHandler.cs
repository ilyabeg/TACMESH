using System.Collections.Concurrent;
using System.Text.Json.Nodes;
using TacMesh.Builder.interfaces;
using TacMesh.Builder.photino_ipc;
using TacMesh.Core.assets.cryptography;
using TacMesh.Core.assets.mission_package;
using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Builder.handlers;

/// <summary>
/// Concrete handler for handling user security keys IPC commands
/// </summary>
public class KeyHandler : IHandler
{
    /// <summary>
    /// Dictionary holding the issued keys entries for each user
    /// </summary>
    private readonly ConcurrentDictionary<string, PrivateUserKeys> _issuedKeys;
    private readonly EcdhKeyExchange _ecdh;
    private readonly EcdsaDigitalSigner _ecdsa;

    // constructor
    public KeyHandler(ConcurrentDictionary<string, PrivateUserKeys> issuedKeys)
    {
        _issuedKeys = issuedKeys;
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
        // read the user's id before issuing him keys
        //
        string? userId = payload?["userId"]?.GetValue<string>()
            ?? throw new ArgumentException("[Key Handler] Expected user id but got none.");

        // generate public keys
        //
        KeyExchangePair ecdhKeyPair = _ecdh.GenerateKeyPair();
        DigitalSignatureKeys ecdsaKeyPair = _ecdsa.GenerateKeys();

        // save user private keys entry
        //
        SaveUserKeys(userId, ecdhKeyPair.PrivateKey, ecdsaKeyPair.PrivateKey);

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

    // adds or updates the user and his private 
    // keys into the issued keys dictionary
    //
    private void SaveUserKeys(string userId, byte[] privateEcdh, byte[] privateEcdsa)
        => _issuedKeys[userId] = new PrivateUserKeys(privateEcdh, privateEcdsa);
}
