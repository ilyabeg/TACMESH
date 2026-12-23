using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using TacMesh.Builder.database;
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

    // Builder database to save data on disk
    private readonly PackageBuilderDatabase _database;

    // constructor
    public SignHandler(PackageBuilderDatabase database)
    {
        _ecdsa = new EcdsaDigitalSigner();
        _database = database;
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
        DigitalSignatureKeys signingKeys = _ecdsa.GenerateKeys(); // generate the siging keys pair

        // get the package bytes and sign it
        //
        byte[] package = GetPackageBytes(payload);
        byte[] signature = _ecdsa.Sign(package, signingKeys.PrivateKey);

        // to do: Save signature in database ...

        // create response IPC message
        //
        IpcMessage response = new IpcMessage(
            IpcType.Response,
            IpcCommand.SignPkg,
            new JsonObject()
            {
                ["missionPkgSignature"] = Convert.ToBase64String(signature),
                ["publicMissionKey"] = Convert.ToBase64String(signingKeys.PublicKey)
            }
        );
        return response;
    }

    // helper to create a byte array from the mission package data
    //
    private byte[] GetPackageBytes(JsonObject? payload)
    {
        if (payload == null)
            throw new JsonException("[Sign Handler] Expected IPC message payload but got null.");

        // remove unwanted data for signature
        // 
        payload.Remove("publicKey");
        payload.Remove("signature");

        // return the IPC message payload as bytes
        //
        return Encoding.UTF8.GetBytes(payload.ToJsonString());
    }
}
