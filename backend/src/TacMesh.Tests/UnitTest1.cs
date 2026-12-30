using System.Security.Cryptography;
using System.Text.Json;
using TacMesh.Core.assets.clocks;
using TacMesh.Core.assets.cryptography;
using TacMesh.Core.assets.graph;
using TacMesh.Core.assets.mission_package;
using TacMesh.Core.assets.node.packet;
using TacMesh.Core.assets.node.packet.validation;
using TacMesh.Core.database;
using TacMesh.Core.interfaces.cryptography;
using TacMesh.Core.packet;
using TacMesh.Core.utils.serializers;

namespace TacMesh.Tests;

public class UnitTest1
{
    [Fact]
    public void TwoNodes_SignAndVerify_HeartbeatAndLinkState()
    {
        EcdsaDigitalSigner ecdsa = new();
        PacketSerializer packetSerializer = new();
        PacketHeaderSerializer headerSerializer = new();
        LinkStateSerializer linkStateSerializer = new();

        // 1. Generate real ECDSA keys for both nodes and build the shared mission-package users map
        DigitalSignatureKeys soldierKeys = ecdsa.GenerateKeys();
        DigitalSignatureKeys medicKeys = ecdsa.GenerateKeys();

        Dictionary<string, ForceUser> users = new()
        {
            ["Soldier-1"] = MakeForceUser("Soldier-1", soldierKeys.PublicKey),
            ["Medic-1"] = MakeForceUser("Medic-1", medicKeys.PublicKey)
        };

        // 2. Wire up Creator + Validator for both nodes
        var (soldierCreator, soldierValidator) = MakeNode("Soldier-1", soldierKeys.PrivateKey, users, ecdsa, headerSerializer);
        var (medicCreator, medicValidator) = MakeNode("Medic-1", medicKeys.PrivateKey, users, ecdsa, headerSerializer);

        // 3. Signed Heartbeats in both directions (serialized -> deserialized like over the network)
        DataPacket soldierHeartbeat = RoundTrip(soldierCreator.CreateHeartbeat("Medic-1", new Location(10, 20).ToBytes()), packetSerializer);
        DataPacket medicHeartbeat = RoundTrip(medicCreator.CreateHeartbeat("Soldier-1", new Location(30, 40).ToBytes()), packetSerializer);

        Assert.True(medicValidator.Validate(soldierHeartbeat));
        Assert.True(soldierValidator.Validate(medicHeartbeat));

        // 4. Signed LinkState with incremented HopCount (simulating a multi-hop relay)
        byte[] lsPayload = [.. new Location(10, 20).ToBytes(), .. linkStateSerializer.Serialize(["Medic-1"])];
        DataPacket soldierLinkstate = soldierCreator.CreateLinkState(lsPayload);
        soldierLinkstate.PacketHeader.IncrementHopCount();

        Assert.True(medicValidator.Validate(RoundTrip(soldierLinkstate, packetSerializer)));

        // 5. Tampered packet must be rejected
        byte[] tampered = packetSerializer.Serialize(soldierCreator.CreateHeartbeat("Medic-1", new Location(11, 22).ToBytes()));
        tampered[PacketHeader.HEADER_SIZE] ^= 0xFF; // corrupt 1 payload byte
        Assert.False(medicValidator.Validate(packetSerializer.Deserialize(tampered)));
    }

    // --- Tiny helpers ---

    private static DataPacket RoundTrip(DataPacket packet, PacketSerializer serializer)
        => serializer.Deserialize(serializer.Serialize(packet));

    private static ForceUser MakeForceUser(string id, byte[] publicEcdsaKey)
    {
        string json = JsonSerializer.Serialize(new { Id = id, Role = UserRole.Soldier, EcdhKey = Array.Empty<byte>(), EcdsaKey = publicEcdsaKey });
        return JsonSerializer.Deserialize<ForceUser>(json)!;
    }

    private static (PacketCreator, PacketValidator) MakeNode(
        string id, byte[] privateEcdsaKey, Dictionary<string, ForceUser> users,
        EcdsaDigitalSigner ecdsa, PacketHeaderSerializer headerSerializer)
    {
        KeyProvider kp = new(new EcdhKeyExchange(), new HkdfKeyDerivation(HashAlgorithmName.SHA256));
        Crypto crypto = new(kp, new AesGcmCipher(), ecdsa, users, new PrivateUserKeys([], privateEcdsaKey));
        LamportClock clock = new();
        SenderCounter counter = new(new NodeDatabase($"test_{id}_{Guid.NewGuid():N}"), id);

        return (
            new PacketCreator(id, clock, counter, crypto, headerSerializer),
            new PacketValidator(clock, headerSerializer, crypto, maxPacketHops: 10)
        );
    }
}