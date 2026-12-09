using TacMesh.Core.database;

namespace TacMesh.Tests;

public class UnitTest1
{
    [Fact]
    public void Test_new_NodeDatabase()
    {
        // Create a fresh database for this test run (unique name avoids leftover rows from previous runs)
        string nodeId = "test_" + Guid.NewGuid().ToString("N")[..8];
        NodeDatabase db = new NodeDatabase(nodeId);

        // Fixed timestamp (round milliseconds so it matches exactly after Unix ms conversion)
        DateTime timestamp = new DateTime(2026, 12, 9, 12, 0, 0, DateTimeKind.Local);

        // Create one sample record for each of the 5 tables
        var pendingMsg = new PendingMessageRecord(
            Message_id: Guid.NewGuid(),
            Priority: 5,
            Ttl: 60_000,
            Created_ms: timestamp,
            Copies_transferred: NodeDatabase.DEFAULT_COPIES_TRANSFERRED,
            Raw_packet: [1, 2, 3]
        );

        var forwardedMsg = new ForwardedMessageUpsertRecord(
            Message_id: Guid.NewGuid(),
            Timestamp_ms: timestamp,
            Hop_count: 2
        );

        var location = new LocationRecord(
            Source_id: "node_1",
            Location_x: 10.5,
            Location_y: 20.5,
            Digital_signature: [4, 5, 6]
        );

        var woundedEvent = new WoundedEventRecord(
            Event_id: 1,
            Location_x: 30.5,
            Location_y: 40.5,
            Urgency_level: 8,
            Timestamp_ms: timestamp,
            Chosen_route: [7, 8, 9]
        );

        var securityState = new SecurityStateUpsertRecord(
            Node_id: "node_1",
            Key_state: [10, 11, 12],
            Sender_counter: 42
        );

        // --- Act ---

        // Write one row into each table
        db.InsertIntoPendingMessages(pendingMsg);
        db.AddOrUpdateForwardedMessages(forwardedMsg);
        db.AddOrUpdateLocations(location);
        db.InsertIntoWoundedEvents(woundedEvent);
        db.AddOrUpdateSecurityState(securityState);

        // Read back all rows from each table
        List<PendingMessageRecord> pendingRows = db.ReadPendingMessages();
        List<ForwardedMessageRecord> forwardedRows = db.ReadForwardedMessages();
        List<LocationRecord> locationRows = db.ReadLocations();
        List<WoundedEventRecord> woundedRows = db.ReadWoundedEvents();
        List<SecurityStateRecord> securityRows = db.ReadSecurityState();

        // --- Assert ---

        // 1. Verify pending_messages row matches what we inserted
        PendingMessageRecord savedPending = Assert.Single(pendingRows);
        Assert.Equal(pendingMsg.Message_id, savedPending.Message_id);
        Assert.Equal(pendingMsg.Priority, savedPending.Priority);
        Assert.Equal(pendingMsg.Ttl, savedPending.Ttl);
        Assert.Equal(pendingMsg.Created_ms, savedPending.Created_ms);
        Assert.Equal(pendingMsg.Copies_transferred, savedPending.Copies_transferred);
        Assert.Equal(pendingMsg.Raw_packet, savedPending.Raw_packet);

        // 2. Verify forwarded_messages row matches what we inserted
        ForwardedMessageRecord savedForwarded = Assert.Single(forwardedRows);
        Assert.Equal(forwardedMsg.Message_id, savedForwarded.Message_id);
        Assert.Equal(forwardedMsg.Timestamp_ms, savedForwarded.Timestamp_ms);
        Assert.Equal(forwardedMsg.Hop_count, savedForwarded.Hop_count);

        // 3. Verify locations row matches what we inserted
        LocationRecord savedLocation = Assert.Single(locationRows);
        Assert.Equal(location.Source_id, savedLocation.Source_id);
        Assert.Equal(location.Location_x, savedLocation.Location_x);
        Assert.Equal(location.Location_y, savedLocation.Location_y);
        Assert.Equal(location.Digital_signature, savedLocation.Digital_signature);

        // 4. Verify wounded_events row matches what we inserted
        WoundedEventRecord savedWounded = Assert.Single(woundedRows);
        Assert.Equal(woundedEvent.Event_id, savedWounded.Event_id);
        Assert.Equal(woundedEvent.Location_x, savedWounded.Location_x);
        Assert.Equal(woundedEvent.Location_y, savedWounded.Location_y);
        Assert.Equal(woundedEvent.Urgency_level, savedWounded.Urgency_level);
        Assert.Equal(woundedEvent.Timestamp_ms, savedWounded.Timestamp_ms);
        Assert.Equal(woundedEvent.Chosen_route, savedWounded.Chosen_route);

        // 5. Verify security_state row matches what we inserted
        SecurityStateRecord savedSecurity = Assert.Single(securityRows);
        Assert.Equal(securityState.Node_id, savedSecurity.Node_id);
        Assert.Equal(securityState.Key_state, savedSecurity.Key_state);
        Assert.Equal(securityState.Sender_counter, savedSecurity.Sender_counter);
    }
}
