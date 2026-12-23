namespace TacMesh.Core.assets.mission_package;

public enum UserRole
{
    Soldier, Medic, Commander
}

public class ForceUser
{
    public string Id { get; private set; }
    public UserRole Role { get; private set; }
    public byte[] EcdhKey { get; private set; }
    public byte[] EcdsaKey { get; private set; }
}
