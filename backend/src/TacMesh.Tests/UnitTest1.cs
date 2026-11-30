using TacMesh.Core.database;

namespace TacMesh.Tests;

public class UnitTest1
{
    [Fact]
    public void Test_NodeDatabase()
    {
        // --- Arrange --- 
        NodeDatabase nodeDB = new NodeDatabase("Node-01");

        // pending message sample
        Guid guid1 = Guid.NewGuid();
        int priority = 10;
        long ttl = 60000;
        DateTime created_ms = DateTime.Now;
        int copies_transferred = 1;
        byte[] raw_packet = [1, 2, 3, 4];

        // forwarded message sample
        Guid guid2 = Guid.NewGuid();
        DateTime timestamp_ms = DateTime.Now;
        byte hop_count = 1;

        // location sample
        string source_id = "Node-01";
        double location_x = 0;
        double location_y = 0;
        byte[] digital_signature = [0, 1, 2];

        // wounded event sample
        int event_id = 1;
        double wounded_location_x = 100;
        double wounded_location_y = 100;
        DateTime wounded_timestamp = DateTime.Now;
        int urgency = 1;
        byte[]? route = [123];

        // security state sample
        string node_id = "Node-02";
        byte[]? key_state = [255];
        long sender_counter = 1;

        // --- Act ---
        nodeDB.InsertIntoPendingMessages(guid1, priority, ttl, created_ms, copies_transferred, raw_packet);
        nodeDB.AddOrUpdateForwardedMessages(guid2, timestamp_ms, hop_count);
        nodeDB.AddOrUpdateLocations(source_id, digital_signature, location_x, location_y);
        nodeDB.InsertIntoWoundedEvents(event_id, wounded_location_x, wounded_location_y, urgency, wounded_timestamp, route);
        nodeDB.AddOrUpdateSecurityState(node_id, key_state, sender_counter);

        // --- Assert ---

        // 1. Pending Messages
        PendingMessageRecord pending = Assert.Single(nodeDB.ReadPendingMessages());
        Assert.Equal(guid1, pending.Message_id);
        Assert.Equal(priority, pending.Priority);
        Assert.Equal(ttl, pending.Ttl);
        Assert.Equal(
            new DateTimeOffset(created_ms).ToUnixTimeMilliseconds(),
            new DateTimeOffset(pending.Created_ms).ToUnixTimeMilliseconds()
        );
        Assert.Equal(copies_transferred, pending.Copies_transferred);
        Assert.Equal(raw_packet, pending.Raw_packet);

        // 2. Forwarded Messages
        ForwardedMessageRecord forwarded = Assert.Single(nodeDB.ReadForwardedMessages());
        Assert.Equal(guid2, forwarded.Message_id);
        Assert.Equal(
            new DateTimeOffset(timestamp_ms).ToUnixTimeMilliseconds(),
            new DateTimeOffset(forwarded.Timestamp_ms).ToUnixTimeMilliseconds()
        );
        Assert.Equal(hop_count, forwarded.Hop_count);

        // 3. Locations
        LocationRecord location = Assert.Single(nodeDB.ReadLocations());
        Assert.Equal(source_id, location.Source_id);
        Assert.Equal(location_x, location.Location_x);
        Assert.Equal(location_y, location.Location_y);
        Assert.Equal(digital_signature, location.Digital_signature);

        // 4. Wounded Events
        WoundedEventRecord wounded = Assert.Single(nodeDB.ReadWoundedEvents());
        Assert.Equal(event_id, wounded.Event_id);
        Assert.Equal(wounded_location_x, wounded.Location_x);
        Assert.Equal(wounded_location_y, wounded.Location_y);
        Assert.Equal(urgency, wounded.Urgency_level);
        Assert.Equal(
            new DateTimeOffset(wounded_timestamp).ToUnixTimeMilliseconds(),
            new DateTimeOffset(wounded.Timestamp_ms).ToUnixTimeMilliseconds()
        );
        Assert.Equal(route, wounded.Chosen_route);

        // 5. Security State
        SecurityStateRecord security = Assert.Single(nodeDB.ReadSecurityState());
        Assert.Equal(node_id, security.Node_id);
        Assert.Equal(key_state, security.Key_state);
        Assert.Equal(sender_counter, security.Sender_counter);
    }
}
