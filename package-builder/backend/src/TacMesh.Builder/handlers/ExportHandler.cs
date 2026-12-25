using System.IO.Compression;
using System.Text;
using System.Text.Json.Nodes;
using Photino.NET;
using TacMesh.Builder.database;
using TacMesh.Builder.interfaces;
using TacMesh.Builder.photino_ipc;
using TacMesh.Builder.database.tables;
using TacMesh.Core.assets.mission_package;

namespace TacMesh.Builder.handlers;

public class ExportHandler : IHandler
{
    // Builder database in order to save the mission package data
    private readonly PackageBuilderDatabase _database;

    // Photino window reference to open a file save dialog for the user
    private readonly PhotinoWindow _window;

    // constant success response IPC message
    private readonly IpcMessage _success = new IpcMessage(
        IpcType.Response,
        IpcCommand.ExportPkg,
        new JsonObject()
        {
            ["success"] = true
        }
    );

    // constant failure response IPC message
    private readonly IpcMessage _failure = new IpcMessage(
        IpcType.Response,
        IpcCommand.ExportPkg,
        new JsonObject()
        {
            ["success"] = false
        }
    );

    // constructor
    public ExportHandler(PackageBuilderDatabase database, PhotinoWindow window)
    {
        _database = database;
        _window = window;
    }

    /// <summary>
    /// Handles Mission Package exporting 
    /// </summary>
    /// <param name="payload">The provided IPC message payload</param>
    /// <returns>
    /// Returns an IPC message response indicating if 
    /// the operation was successful or not
    /// </returns>
    public IpcMessage Handle(JsonObject? payload)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(payload, nameof(payload));

            // read the payload as the mission package
            //
            MissionPackage package = MissionPackage.Deserialize(payload);

            string? zipLocation = GetZipLocation(package.MissionId); // ask user for the exported pkg zip

            // return failure if user cancelled the save location
            //
            if (string.IsNullOrWhiteSpace(zipLocation))
                return _failure;

            // create the zip archive for the mission package 
            // at the selected location
            //
            CreatePackageZip(package, zipLocation!);
            SaveToDatabase(package);
            return _success;
        }
        catch (Exception e)
        {
            Console.WriteLine($"[Export Handler] Error handling exporting mission package due to: \"{e.Message}\"");
            return _failure;
        }
    }

    /// <summary>
    /// Asks the user for the location in which to save the zip archive
    /// </summary>
    /// <returns>The selected location to save the zip file by the user</returns>
    private string? GetZipLocation(string missionId)
    {
        // photino window save file dialog (works cross platform)
        //
        string? location = null;

        // _window.Invoke() opens the save file dialog on the main UI thread,
        // since this function is executed through Task.Run() in IpcListener
        //
        _window.Invoke(() =>
        {
            location = _window.ShowSaveFile(
                title: "Package save location",
                defaultPath: $"{missionId}.tacpkg", // the default name
                filters: [("TACMESH Mission Package", ["tacpkg"])]
            );
        });

        // is the location wasn't cancelled, add the file extension if missing
        //
        if (!string.IsNullOrEmpty(location) && !location.EndsWith(".tacpkg", StringComparison.OrdinalIgnoreCase))
            location += ".tacpkg";

        return location;
    }

    public static void CreatePackageZip(MissionPackage package, string location)
    {
        if (!File.Exists(package.DemFile))
            throw new FileNotFoundException("[Export Handler] DEM file not found.", package.DemFile);

        // create the zip archive at the save location provided by the user
        //
        using FileStream stream = File.Create(location);
        using ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Create);

        // create metadata json file
        //
        string metadata = package.SerializeMetadata();
        CreateZipEntry(archive, entryName: "metadata.json", GetRawBytes(metadata));

        // create users json file
        //
        string users = package.SerializeUsers();
        CreateZipEntry(archive, entryName: "users.json", GetRawBytes(users));

        // create security directory with key & signature files
        //
        byte[] missionKey = package.PublicKey;
        byte[] signature = package.Signature;
        CreateZipEntry(archive, entryName: "security/mission_key.bin", missionKey);
        CreateZipEntry(archive, entryName: "security/signature.bin", signature);

        // create elevation directory with dted & viewshed (if exists) files
        //
        CreateZipEntry(archive, entryName: "elevation/elevation_model.dt2", package.DemFile);
        if (package.HostilesViewshed != null)
            CreateZipEntry(archive, entryName: "elevation/enemy_viewshed.bin", package.HostilesViewshed);
    }

    /// <summary>
    /// Creates an entry inside the zip archive 
    /// and writes the provided bytes into it
    /// </summary>
    private static void CreateZipEntry(ZipArchive archive, string entryName, byte[] entryBytes)
    {
        ZipArchiveEntry entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);

        // writes to the stream which represents 
        // the contents of the entry
        //
        using (Stream entryStream = entry.Open())
        {
            entryStream.Write(entryBytes);
        }
    }

    /// <summary>
    /// Creates an entry inside from the provided file 
    /// path and puts it inside the zip archive 
    /// </summary>
    private static void CreateZipEntry(ZipArchive archive, string entryName, string filePath)
    {
        archive.CreateEntryFromFile(
            sourceFileName: filePath,
            entryName: entryName,
            compressionLevel: CompressionLevel.Optimal
        );
    }

    private static byte[] GetRawBytes(string json) => Encoding.UTF8.GetBytes(json);

    /// <summary>
    /// Saves the Mission Package data into the Builder Database
    /// </summary>
    /// <param name="package">The provided Mission Package</param>
    private void SaveToDatabase(MissionPackage package)
    {
        // insert into table and get the inserted id
        //
        long packageId = _database.InsertIntoPackages(package);

        // insert each user into users table
        //
        package.Users.ForEach(user =>
        {
            // insert into table and get the inserted id
            //
            long userId = _database.InsertIntoUsers(user);

            // insert also into packages X users with the
            // user and package ids
            //
            _database.InsertIntoPackagesUsers(
                new PackagesUsersTableRecord(Package_id: packageId, User_id: userId)
            );
        });
    }
}
