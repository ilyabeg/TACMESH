namespace TacMesh.Core.database
{    
    // Database Records class holding the record definitions for every
    // Node Database sql table row record and colunm field types.
    //
    public record PendingMessageRecord(Guid Message_id, int Priority, long Ttl, DateTime Created_ms, int Copies_transferred, byte[] Raw_packet);
    public record ForwardedMessageRecord(Guid Message_id, DateTime Timestamp_ms, byte Hop_count);
    public record LocationRecord(string Source_id, double Location_x, double Location_y, byte[] Digital_signature);
    public record WoundedEventRecord(int Event_id, double Location_x, double Location_y, int Urgency_level, DateTime Timestamp_ms, byte[]? Chosen_route);
    public record SecurityStateRecord(string Node_id, byte[]? Key_state, long Sender_counter);
}
