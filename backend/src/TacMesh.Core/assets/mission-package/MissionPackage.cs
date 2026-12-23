using TacMesh.Core.assets.graph;

namespace TacMesh.Core.assets.mission_package;

public class MissionPackage
{
    public string MissionId { get; private set; }
    public double Version { get; private set; }
    public byte[] PublicKey { get; private set; }
    public List<ForceUser> Users { get; private set; }
    public string DemFile { get; private set; }
    public Location RescuePoint { get; private set; }
    public byte[] Signature { get; private set; }
    public List<Location>? HostilePoints { get; private set; }
    public byte[]? HostilesViewshed { get; private set; }
    public ScenarioParams? ScenarioParams { get; private set; }
}
