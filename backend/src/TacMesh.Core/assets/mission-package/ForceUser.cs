using System.Text.Json.Serialization;

namespace TacMesh.Core.assets.mission_package;

public enum UserRole
{
    Soldier, Medic, Commander
}

public class ForceUser
{
    [JsonInclude]
    public string Id { get; private set; }
    [JsonInclude]
    public UserRole Role { get; private set; }
    [JsonInclude]
    public byte[] EcdhKey { get; private set; }
    [JsonInclude]
    public byte[] EcdsaKey { get; private set; }
}
