using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TacMesh.Core.assets.cryptography;
using TacMesh.Core.assets.graph;
using TacMesh.Core.assets.mission_package;
using TacMesh.Core.interfaces.cryptography;
namespace TacMesh.Tests;

public class UnitTest1
{
    private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public void ValidPackage_LoadsAndVerifies()
    {
        (string pkgPath, _) = CreateSignedPackage();

        MissionPackage loaded = new MissionPackageLoader(new EcdsaDigitalSigner()).LoadAndVerify(pkgPath);

        Assert.Equal("OP-ALPHA", loaded.MissionId);
        Assert.Equal(2, loaded.Users.Count);
    }

    [Fact]
    public void TamperedPackage_Throws()
    {
        (string pkgPath, _) = CreateSignedPackage();

        // Tamper with users.json inside the zip
        using (ZipArchive zip = ZipFile.Open(pkgPath, ZipArchiveMode.Update))
        {
            zip.GetEntry(MissionPackage.UsersEntry)!.Delete();
            WriteEntry(zip, MissionPackage.UsersEntry, Encoding.UTF8.GetBytes("[]"));
        }

        MissionPackageLoader loader = new MissionPackageLoader(new EcdsaDigitalSigner());
        Assert.Throws<Exception>(() => loader.LoadAndVerify(pkgPath));
    }

    [Fact]
    public void TwoNodes_EncryptAndAuthenticate_NoHandshake()
    {
        (string pkgPath, var privKeys) = CreateSignedPackage();
        EcdsaDigitalSigner ecdsa = new EcdsaDigitalSigner();
        KeyProvider keyProvider = new KeyProvider(new EcdhKeyExchange(), new HkdfKeyDerivation(HashAlgorithmName.SHA256));
        AesGcmCipher aes = new AesGcmCipher();

        // Both nodes verify the same .tacpkg at startup (never met before)
        MissionPackage pkg = new MissionPackageLoader(ecdsa).LoadAndVerify(pkgPath);
        ForceUser soldierPub = pkg.Users.Single(u => u.Id == "Soldier-1");
        ForceUser medicPub = pkg.Users.Single(u => u.Id == "Medic-1");

        // Soldier-1 encrypts & signs first message to Medic-1 (no handshake!)
        byte[] msg = Encoding.UTF8.GetBytes("Need medic at grid 34,12");
        KeyProviderOutput sendKey = keyProvider.ProvideKey(privKeys["Soldier-1"].PrivateEcdh, medicPub.EcdhKey, Crypto.EncryptionKeySize);
        AuthenticatedEncryption encrypted = aes.Encrypt(msg, sendKey.OutputKey);
        byte[] sig = ecdsa.Sign(encrypted.Ciphertext, privKeys["Soldier-1"].PrivateEcdsa);

        // Medic-1 verifies Soldier-1 offline & decrypts the message
        Assert.True(ecdsa.Verify(encrypted.Ciphertext, sig, soldierPub.EcdsaKey));
        KeyProviderOutput recvKey = keyProvider.ProvideKey(privKeys["Medic-1"].PrivateEcdh, soldierPub.EcdhKey, Crypto.EncryptionKeySize, sendKey.Salt);
        Assert.Equal("Need medic at grid 34,12", Encoding.UTF8.GetString(aes.Decrypt(encrypted, recvKey.OutputKey)));
    }

    // --- Tiny helper: creates a real signed .tacpkg + each user's PrivateUserKeys ---
    private static (string pkgPath, Dictionary<string, PrivateUserKeys> privKeys) CreateSignedPackage()
    {
        EcdhKeyExchange ecdh = new EcdhKeyExchange();
        EcdsaDigitalSigner ecdsa = new EcdsaDigitalSigner();
        var privKeys = new Dictionary<string, PrivateUserKeys>();
        var users = new List<object>();

        foreach (var (id, role) in new[] { ("Soldier-1", UserRole.Soldier), ("Medic-1", UserRole.Medic) })
        {
            KeyExchangePair dh = ecdh.GenerateKeyPair();
            DigitalSignatureKeys ds = ecdsa.GenerateKeys();
            privKeys[id] = new PrivateUserKeys(dh.PrivateKey, ds.PrivateKey);
            users.Add(new { id, role, ecdhKey = dh.PublicKey, ecdsaKey = ds.PublicKey });
        }

        byte[] meta = JsonSerializer.SerializeToUtf8Bytes(new { missionId = "OP-ALPHA", version = 1.0, rescuePoint = new Location(10, 20) }, _json);
        byte[] usersBytes = JsonSerializer.SerializeToUtf8Bytes(users, _json);
        byte[] dem = [1, 2, 3, 4];

        DigitalSignatureKeys missionKey = ecdsa.GenerateKeys(); // private key never leaves here
        byte[] sig = ecdsa.Sign(MissionPackage.CombineForSignature(meta, usersBytes, null, dem), missionKey.PrivateKey);

        string pkgPath = Path.Combine(Path.GetTempPath(), $"tacmesh_{Guid.NewGuid():N}.tacpkg");
        using (ZipArchive zip = ZipFile.Open(pkgPath, ZipArchiveMode.Create))
        {
            WriteEntry(zip, MissionPackage.MetadataEntry, meta);
            WriteEntry(zip, MissionPackage.UsersEntry, usersBytes);
            WriteEntry(zip, MissionPackage.MissionKeyEntry, missionKey.PublicKey);
            WriteEntry(zip, MissionPackage.SignatureEntry, sig);
            WriteEntry(zip, MissionPackage.ElevationEntry, dem);
        }
        return (pkgPath, privKeys);
    }

    private static void WriteEntry(ZipArchive zip, string name, byte[] data)
    {
        using Stream s = zip.CreateEntry(name).Open();
        s.Write(data);
    }
}
