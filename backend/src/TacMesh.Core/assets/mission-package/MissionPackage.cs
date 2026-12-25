using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using TacMesh.Core.assets.graph;

namespace TacMesh.Core.assets.mission_package;

/// <summary>
/// Mission Package metadata representation
/// </summary>
internal record PackageMetadata(
    string MissionId,
    double Version,
    Location RescuePoint,
    List<Location>? HostilePoints,
    ScenarioParams? ScenarioParams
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

    // --- helper serialization methods ---

    // json serializer options for serialization
    private static readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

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
}
