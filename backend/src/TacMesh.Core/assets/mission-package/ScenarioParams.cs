using System.Text.Json.Serialization;

namespace TacMesh.Core.assets.mission_package;

// --- scenario params constants ---

// routing protocol
public enum RoutingProtocol
{
    Epidemic,
    PRoPHET
}

// heartbeats delay
public enum HeartbeatsDelay // in ms
{
    Min = 2000,
    Max = 7000,
    Default = 5000
}

// hops
public enum Hops
{
    Min = 1,
    Max = 255
}

// packet buffer capacity
public enum BufferCapacity
{
    Min = 1000,
    Max = 4200
}

// radio range
public enum RadioRange
{
    Min = 150,
    Max = 400,
    Default = 250
}

// packet delay range
public record PacketDelayRange(int Min, int Max);

public enum PacketDelay
{
    Min = 5,
    Max = 10
}

public class ScenarioParams
{
    // --- fields ---
    [JsonInclude]
    public RoutingProtocol RoutingProtocol { get; private set; }
    [JsonInclude]
    public int HeartbeatsDelay { get; private set; }
    [JsonInclude]
    public byte MaxPacketHops { get; private set; }
    [JsonInclude]
    public int PacketBufferCap { get; private set; }
    [JsonInclude]
    public int MaxRadioRange { get; private set; }
    [JsonInclude]
    public PacketDelayRange PacketDelayRange { get; private set; }

    // routing protocol
    public const RoutingProtocol DefaultProtocol = RoutingProtocol.PRoPHET;
}
