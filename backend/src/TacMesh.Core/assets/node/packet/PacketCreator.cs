using TacMesh.Core.assets.clocks;
using TacMesh.Core.assets.cryptography;
using TacMesh.Core.packet;
using TacMesh.Core.utils.serializers;

namespace TacMesh.Core.assets.node.packet;

public class PacketCreator
{
    // dependencies
    private readonly string _srcId;
    private readonly LamportClock _lamportClock;
    private readonly SenderCounter _senderCounter;
    private readonly Crypto _crypto;
    private readonly PacketHeaderSerializer _headerSerializer;

    // constructor 
    public PacketCreator(string srcId, LamportClock lamportClock, SenderCounter senderCounter, Crypto crypto, PacketHeaderSerializer headerSerializer)
    {
        _srcId = srcId;
        _lamportClock = lamportClock;
        _senderCounter = senderCounter;
        _crypto = crypto;
        _headerSerializer = headerSerializer;
    }

    /// <summary>
    /// Creates a new Heartbeat Packet ready for transmission
    /// </summary>
    /// <param name="destId">The destination ID</param>
    /// <param name="payload">The packet payload</param>
    /// <returns>A DataPacket of type Heartbeat</returns>
    public DataPacket CreateHeartbeat(string destId, byte[] payload)
    {
        return CreatePacket(
            PacketType.Heartbeat,
            destId,
            payload,
            encrypt: false,
            advanceClock: true
        );
    }

    /// <summary>
    /// Creates a new Link State Packet ready for transmission
    /// </summary>
    /// <param name="payload">The packet payload</param>
    /// <returns>A DataPacket of type LinkState</returns>
    public DataPacket CreateLinkState(byte[] payload)
    {
        return CreatePacket(
            PacketType.LinkState,
            PacketHeader.ALL_SPECIFIER,
            payload,
            encrypt: false,
            advanceClock: true
        );
    }

    /// <summary>
    /// Creates a new User Message Packet ready for transmission
    /// </summary>
    /// <param name="destId">The destination ID</param>
    /// <param name="payload">The packet payload</param>
    /// <param name="priority">The packet priotiry (optional)</param>
    /// <param name="ttl">The packet time-to-live (optional)</param>
    /// <returns>A DataPacket of type UserMessage</returns>
    public DataPacket CreateUserMessage(string destId, byte[] payload, byte? priority = null, long? ttl = null)
    {
        return CreatePacket(
            PacketType.UserMessage,
            destId,
            payload,
            encrypt: true,
            priority: priority,
            ttl: ttl
        );
    }

    /// <summary>
    /// Creates a new Routing Exchange Packet ready for transmission
    /// </summary>
    /// <param name="dstId">The destination ID</param>
    /// <param name="payload">The packet payload</param>
    /// <returns>A DataPacket of type RoutingExchange</returns>
    public DataPacket CreateRoutingExchange(string dstId, byte[] payload)
    {
        return CreatePacket(
            PacketType.RoutingExchange,
            dstId,
            payload,
            encrypt: false
        );
    }

    private DataPacket CreatePacket(
        PacketType packetType,
        string destinationID,
        byte[] payload,
        bool encrypt,
        bool advanceClock = false,
        byte? priority = null,
        long? ttl = null
    )
    {
        // init data packet packet header
        //
        PacketHeader header = new PacketHeader(
            msgType: packetType,
            srcID: _srcId,
            dstID: destinationID,
            msgID: Guid.NewGuid(),
            logicalClock: advanceClock ? _lamportClock.GetNext() : _lamportClock.GetCurrent(),
            senderCounter: _senderCounter.GetCurrent(),
            priority: priority ?? PacketHeader.DEF_PRIORITY,
            ttl: ttl ?? PacketHeader.DEFAULT_TTL
        );

        // encrypt payload if specified
        //
        if (encrypt) payload = _crypto.Encrypt(payload, destinationID);

        // serialize header bytes fitting for a 
        // signature & combine with payload
        //
        byte[] headerSigBytes = _headerSerializer.Serialize(header, excludeHops: true);
        byte[] bytesForSignature = [.. headerSigBytes, .. payload];

        // sign the data packet and create it
        //
        byte[] signature = _crypto.Sign(bytesForSignature);
        return new DataPacket(header, payload, signature);
    }
}
