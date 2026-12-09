namespace TacMesh.Core.database
{
    /// <summary>
    /// The definition of a Pending Messages table row record
    /// </summary>
    public record PendingMessageRecord(
        Guid Message_id,
        int Priority,
        long Ttl,
        DateTime Created_ms,
        int Copies_transferred,
        byte[] Raw_packet
    );

    /// <summary>
    /// Definition of the Pending Messages update parameters
    /// </summary>
    public record PendingMessageUpdateRecord(
        Guid Message_id,
        int? Priority = null,
        long? Ttl = null,
        DateTime? Created_ms = null,
        int? Copies_transferred = null,
        byte[]? Raw_packet = null
    );

    /// <summary>
    /// The definition of the Forwarded Messages row record
    /// </summary>
    public record ForwardedMessageRecord(
        Guid Message_id,
        DateTime Timestamp_ms,
        byte Hop_count
    );

    /// <summary>
    /// definition of the update/insert Forwarded Messages row record params
    /// </summary>
    public record ForwardedMessageUpsertRecord(
        Guid Message_id,
        DateTime? Timestamp_ms = null,
        byte? Hop_count = null
    );

    /// <summary>
    /// The definition of the Locations row record
    /// </summary>
    public record LocationRecord(
        string Source_id,
        double Location_x,
        double Location_y,
        byte[] Digital_signature
    );

    /// <summary>
    /// The definition of the Wounded Events row record
    /// </summary>
    public record WoundedEventRecord(
        int Event_id,
        double Location_x,
        double Location_y,
        int Urgency_level,
        DateTime Timestamp_ms,
        byte[]? Chosen_route
    );

    /// <summary>
    /// Definition of the Wounded Events update parameters
    /// </summary>
    public record WoundedEventUpdateRecord(
        int Event_id,
        double? Location_x = null,
        double? Location_y = null,
        int? Urgency_level = null,
        DateTime? Timestamp_ms = null,
        byte[]? Chosen_route = null
    );

    /// <summary>
    /// The definition of the Security State row record
    /// </summary>
    public record SecurityStateRecord(
        string Node_id,
        byte[]? Key_state,
        long Sender_counter
    );

    /// <summary>
    /// Definition of the update/insert parameters for the security state table
    /// </summary>
    public record SecurityStateUpsertRecord(
        string Node_id,
        byte[]? Key_state = null,
        long? Sender_counter = null
    );
}
