using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using TacMesh.Core.assets.graph;

namespace TacMesh.Core.assets.mission_package;

/// <summary>
/// Mission Package metadata representation
/// </summary>
public record PackageMetadata(
    string MissionId,
    double Version,
    Location RescuePoint,
    List<Location>? HostilePoints,
    ScenarioParams? ScenarioParams
);

/// <summary>
/// Mission Package bytes representation
/// </summary>
public record MissionPackageBytes(
    byte[] Metadata,
    byte[] Users,
    byte[]? Viewshed,
    byte[] DemBytes,
    byte[] Signature,
    byte[] PublicKey
);

public class MissionPackage
{
    [JsonInclude]
    public string MissionId { get; private set; }
    [JsonInclude]
    public double Version { get; private set; }
    [JsonInclude]
    public byte[] PublicKey { get; private set; }
    [JsonInclude]
    public List<ForceUser> Users { get; private set; }
    [JsonInclude]
    public string DemFile { get; private set; }
    [JsonInclude]
    public Location RescuePoint { get; private set; }
    [JsonInclude]
    public byte[] Signature { get; private set; }
    [JsonInclude]
    public List<Location>? HostilePoints { get; private set; }
    [JsonInclude]
    public byte[]? HostilesViewshed { get; private set; }
    [JsonInclude]
    public ScenarioParams? ScenarioParams { get; private set; }

    [JsonIgnore]
    private byte[]? _demBytes; // the Dted file bytes for reading the file

    // --- zip file constant entry names ---
    public const string MetadataEntry = "metadata.json";
    public const string UsersEntry = "users.json";
    public const string MissionKeyEntry = "security/mission_key.bin";
    public const string SignatureEntry = "security/signature.bin";
    public const string ElevationEntry = "elevation/elevation_model.dt2";
    public const string ViewshedEntry = "elevation/enemy_viewshed.bin";

    // --- helper serialization methods ---

    // json serializer options for serialization
    private static readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>
    /// Gets the Digital Elevation Model bytes from the DTED file path
    /// </summary>
    /// <returns>An array of the Elevation data bytes</returns>
    public byte[] GetElevationModelBytes()
    {
        // read bytes if still missing
        //
        if (_demBytes == null)
            _demBytes = File.ReadAllBytes(DemFile);

        return _demBytes;
    }

    /// <summary>
    /// Deserializer helper to deserialize a provided 
    /// json object into a Mission Package object
    /// </summary>
    /// <param name="packageJson">
    /// The provided json object which must contain a valid 
    /// representation of a mission package in json format
    /// </param>
    /// <returns>The deserialized Mission Package object</returns>
    /// <exception cref="JsonException">
    /// Thrown if the provided json is invalid
    /// </exception>
    public static MissionPackage Deserialize(JsonObject? packageJson)
    {
        return packageJson.Deserialize<MissionPackage>(_options)
            ?? throw new JsonException("[Mission Package] Couldn't deserialize payload as a Mission Package.");
    }

    /// <summary>
    /// Coverts provided Package byte parts into a MissionPackage object.
    /// </summary>
    /// <param name="packageBytes">The provided package bytes</param>
    /// <returns>The Mission Package object from the bytes</returns>
    public static MissionPackage FromBytes(MissionPackageBytes packageBytes)
    {
        PackageMetadata metadata = JsonSerializer.Deserialize<PackageMetadata>(packageBytes.Metadata, _options)
            ?? throw new Exception("[Mission Package] Couldn't deserialize metadata.");
        List<ForceUser> users = JsonSerializer.Deserialize<List<ForceUser>>(packageBytes.Users, _options)
            ?? throw new Exception("[Mission Package] Couldn't deserialize users.");

        return new MissionPackage
        {
            MissionId = metadata.MissionId,
            Version = metadata.Version,
            RescuePoint = metadata.RescuePoint,
            HostilePoints = metadata.HostilePoints,
            ScenarioParams = metadata.ScenarioParams,
            Users = users,
            PublicKey = packageBytes.PublicKey,
            Signature = packageBytes.Signature,
            HostilesViewshed = packageBytes.Viewshed,
            _demBytes = packageBytes.DemBytes
        };
    }

    /// <summary>
    /// Serializes the package metadata into json representation
    /// </summary>
    /// <returns>A json format string of the metadata</returns>
    public string SerializeMetadata()
    {
        PackageMetadata metadata = new PackageMetadata(
            MissionId,
            Version,
            RescuePoint,
            HostilePoints,
            ScenarioParams
        );
        // serialize the metadata into json representation
        return JsonSerializer.Serialize(metadata, _options);
    }

    /// <summary>
    /// Serializes the package users list into json representation
    /// </summary>
    /// <returns>A json format string of the users</returns>
    public string SerializeUsers() => JsonSerializer.Serialize(Users, _options);

    /// <summary>
    /// Provides the Mission Package bytes to sign 
    /// using the private mission key
    /// </summary>
    /// <returns>The Mission Package bytes ready for signature</returns>
    public byte[] GetBytesForSignature()
    {
        // metadata and users bytes
        byte[] metadata = Encoding.UTF8.GetBytes(SerializeMetadata());
        byte[] users = Encoding.UTF8.GetBytes(SerializeUsers());

        // dem file bytes
        byte[] demBytes = GetElevationModelBytes();

        // combined package bytes to sign
        return CombineForSignature(metadata, users, HostilesViewshed, demBytes);
    }

    /// <summary>
    /// Combines the mandatory data for signature on the
    /// MissionPackage into one byte array
    /// </summary>
    /// <param name="metadata">The package metadata bytes</param>
    /// <param name="users">The package users list bytes</param>
    /// <param name="viewshed">The package viewshed calculations bytes</param>
    /// <param name="demBytes">The package DEM file bytes</param>
    /// <returns>
    /// A combined byte array containing all of the data of the 
    /// package ready for signature as one collection
    /// </returns>
    public static byte[] CombineForSignature(
        byte[] metadata, byte[] users, byte[]? viewshed, byte[] demBytes)
    {
        viewshed = viewshed ?? [];
        return [.. metadata, .. users, .. viewshed, .. demBytes];
    }
}
