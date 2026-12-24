using TacMesh.Core.database.tables;

namespace TacMesh.Core.database
{
    /// <summary>
    /// The only database active in the field: pending and passed messages, 
    /// encryption key state per node, position history, casualty evacuation events
    /// </summary>
    public class NodeDatabase : Database
    {
        // default copies transferred value for new pending messages
        public const int DEFAULT_COPIES_TRANSFERRED = 0;

        // cnostant node sql script name
        private const string _scriptName = "node-database-script.sql";

        // --- database tables ---
        private readonly PendingMessagesTable _pendingMessages;
        private readonly ForwardedMessagesTable _forwardedMessages;
        private readonly LocationsTable _locationsTable;
        private readonly WoundedEventsTable _woundedEvents;
        private readonly SecurityStateTable _securityState;

        // constructor
        public NodeDatabase(string databaseName) : base(
            databaseName,
            Path.Combine(AppContext.BaseDirectory, _scriptName)
        )
        {
            // initialize the database tables and inject executer
            //
            _pendingMessages = new PendingMessagesTable(DatabaseExecutor);
            _forwardedMessages = new ForwardedMessagesTable(DatabaseExecutor);
            _locationsTable = new LocationsTable(DatabaseExecutor);
            _woundedEvents = new WoundedEventsTable(DatabaseExecutor);
            _securityState = new SecurityStateTable(DatabaseExecutor);
        }

        // --- database tables methods ---

        // --- Pending Messages ---

        /// <summary>
        /// Pending Message inserter. Inserts a new row into the pending messages
        /// table using the provided parameters.
        /// </summary>
        public void InsertIntoPendingMessages(PendingMessageRecord insertRecord) => _pendingMessages.Insert(insertRecord);

        /// <summary>
        /// Pending Messages Table updater. updates and exisisting row in the table
        /// using the provided parameters.
        /// </summary>
        public void UpdatePendingMessages(PendingMessageUpdateRecord updateRecord) => _pendingMessages.Update(updateRecord);

        /// <summary>
        /// Increments the copies transferred count for a specific pending message if it exists.
        /// If the message does not exist, safely changes 0 rows.
        /// </summary>
        /// <param name="message_id">The message ID for which to increment copies transferred</param>
        public void IncCopiesTransferred(Guid message_id) => _pendingMessages.IncCopiesTransferred(message_id);

        /// <summary>
        /// Pending Message deleter. deletes a row from the pending messages tables
        /// based on the provided message id.
        /// </summary>
        /// <param name="message_id">The message id row to remove from the table</param>
        /// <returns>True if succsessfuly deleted, False otherwise</returns>
        public bool DeletePendingMessage(Guid message_id) => _pendingMessages.Delete(message_id);

        /// <summary>
        /// Reads all of the pending messages records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<PendingMessageRecord> ReadPendingMessages() => _pendingMessages.Read();


        // --- Forwarded Messages ---

        /// <summary>
        /// Forwarded Messages Table updater. Inserts a new forwarded message row if the 
        /// message_id does not exist in the table yet. Otherwise, updates the existing
        /// row using the provided parameters.
        /// </summary>
        public void AddOrUpdateForwardedMessages(ForwardedMessageUpsertRecord insertRecord) => _forwardedMessages.Upsert(insertRecord);

        /// <summary>
        /// Reads all of the forwarded messages records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<ForwardedMessageRecord> ReadForwardedMessages() => _forwardedMessages.Read();


        // --- Locations ---

        /// <summary>
        /// Locations Table updater. Inserts a new location report row if the 
        /// source_id does not exist in the table yet. Otherwise, updates the existing
        /// row using the provided parameters.
        /// </summary>
        public void AddOrUpdateLocations(LocationRecord insertRecord) => _locationsTable.Upsert(insertRecord);

        /// <summary>
        /// Reads all of the location records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<LocationRecord> ReadLocations() => _locationsTable.Read();


        // --- Wounded Events ---

        /// <summary>
        /// Wounded Events Table inserter. Inserts a new row into the wounded events
        /// table using the provided parameters.
        /// </summary>
        public void InsertIntoWoundedEvents(WoundedEventRecord insertRecord) => _woundedEvents.Insert(insertRecord);

        /// <summary>
        /// Wounded Events Table updater. updates and exisisting row in the table
        /// using the provided parameters.
        /// </summary>
        public void UpdateWoundedEvents(WoundedEventUpdateRecord updateRecord) => _woundedEvents.Update(updateRecord);

        /// <summary>
        /// Reads all of the wounded events records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<WoundedEventRecord> ReadWoundedEvents() => _woundedEvents.Read();


        // --- Security State ---

        /// <summary>
        /// Security State Table updater. Inserts a new security state row if the 
        /// node_id does not exist in the table yet. Otherwise, updates the existing
        /// row using the provided parameters.
        /// </summary>
        public void AddOrUpdateSecurityState(SecurityStateUpsertRecord insertRecord) => _securityState.Upsert(insertRecord);

        /// <summary>
        /// Reads all of the security state records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<SecurityStateRecord> ReadSecurityState() => _securityState.Read();
    }
}
