using System.IO.Compression;
using TacMesh.Core.interfaces.cryptography;

namespace TacMesh.Core.assets.mission_package;

/// <summary>
/// Mission Package Loader class to load the Mission Package
/// file into a concrete MissionPackage object
/// </summary>
public class MissionPackageLoader
{
    // dependencies
    private readonly IDigitalSigner _digitalSigner;

    // constructor
    public MissionPackageLoader(IDigitalSigner signer)
    {
        _digitalSigner = signer;
    }

    /// <summary>
    /// Loads a provided mission package file path into 
    /// a concrete MissionPackage object and verifies it 
    /// against the mission package trust anchor (public mission key)
    /// </summary>
    /// <param name="filePath">The Mission Package file path</param>
    /// <returns>The MissionPackage from the provided file</returns> 
    /// <exception cref="Exception">
    /// Throws if the Mission Package verification failed
    /// </exception>
    public MissionPackage LoadAndVerify(string filePath)
    {
        // load the mission package bytes from zip
        //
        MissionPackageBytes packageBytes = Load(filePath);

        byte[] bytesToVerify = MissionPackage.CombineForSignature(
            packageBytes.Metadata,
            packageBytes.Users,
            packageBytes.Viewshed,
            packageBytes.DemBytes
        );

        // verify the package bytes and return MissionPackage if valid
        //
        if (!Verify(bytesToVerify, packageBytes.Signature, packageBytes.PublicKey))
            throw new Exception("[Mission Package Loader] Failed to verify the provided Mission Package.");

        return MissionPackage.FromBytes(packageBytes);
    }

    // Loads the mission package from the provided zip file path
    //
    private MissionPackageBytes Load(string filePath)
    {
        if (!File.Exists(filePath))
            throw new ArgumentException("[Mission Package Loader] Couldn't find Mission Package file.", paramName: nameof(filePath));

        // open the zip archive of the Mission Package zip
        //
        using ZipArchive archive = ZipFile.Open(filePath, ZipArchiveMode.Read);

        // read package data
        //
        byte[] metadata = GetEntryData(archive, MissionPackage.MetadataEntry);
        byte[] users = GetEntryData(archive, MissionPackage.UsersEntry);
        byte[]? viewshed = GetOptionalEntryData(archive, MissionPackage.ViewshedEntry);
        byte[] demBytes = GetEntryData(archive, MissionPackage.ElevationEntry);
        byte[] signature = GetEntryData(archive, MissionPackage.SignatureEntry);
        byte[] publicKey = GetEntryData(archive, MissionPackage.MissionKeyEntry);

        return new MissionPackageBytes(
            metadata,
            users,
            viewshed,
            demBytes,
            signature,
            publicKey
        );
    }

    // opens a specified entry from the zip archive 
    // and returns the binary data from it
    //
    private byte[] GetEntryData(ZipArchive archive, string entryName)
    {
        byte[]? entryData = GetOptionalEntryData(archive, entryName);
        if (entryData == null)
            throw new Exception($"[Mission Package Loader] No entry by the name of \"{entryName}\" was found inside the package zip.");

        return entryData;
    }

    // opens a specified entry from the zip archive 
    // and returns the binary data from it, or null 
    // if the entry is missing
    //
    private byte[]? GetOptionalEntryData(ZipArchive archive, string entryName)
    {
        ZipArchiveEntry? entry = archive.GetEntry(entryName);
        if (entry == null) return null;

        // open entry and copy the data into a memory stream
        //
        using Stream entryStream = entry.Open();
        using MemoryStream memoryStream = new MemoryStream();
        entryStream.CopyTo(memoryStream);

        return memoryStream.ToArray();
    }

    // verifies the mission package data for signature against it's 
    // signature and public mission key
    // 
    private bool Verify(byte[] package, byte[] signature, byte[] packageKey) => _digitalSigner.Verify(package, signature, packageKey);
}
