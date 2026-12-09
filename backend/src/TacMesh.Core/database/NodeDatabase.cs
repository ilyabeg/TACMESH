using Microsoft.Data.Sqlite;
using TacMesh.Core.database.tables;

namespace TacMesh.Core.database
{
    /// <summary>
    /// The only database active in the field: pending and passed messages, 
    /// encryption key state per node, position history, casualty evacuation events
    /// </summary>
    public class NodeDatabase
    {
        // default copies transferred value for new pending messages
        public const int DEFAULT_COPIES_TRANSFERRED = 0;

        private readonly string _scriptPath; // the node database script file path
        private const string _nodeDbScript = "node-database-script.sql"; // the node database script file name
        private const string _databasesDirectory = "databases"; // the constant databases directory name

        // --- database tables ---
        private readonly PendingMessagesTable _pendingMessages;
        private readonly ForwardedMessagesTable _forwardedMessages;
        private readonly LocationsTable _locationsTable;
        private readonly WoundedEventsTable _woundedEvents;
        private readonly SecurityStateTable _securityState;


        // constructor
        public NodeDatabase(string nodeId)
        {
            if (string.IsNullOrWhiteSpace(nodeId)) 
                throw new ArgumentException(message: "[NodeDatabase] nodeId must not be null!");

            // create the databases directory at runtime in the Engine bin directory
            //
            string databaseDirectory = Path.Combine(AppContext.BaseDirectory, _databasesDirectory);
            Directory.CreateDirectory(databaseDirectory);

            // create the node database db file path inside the databases directory
            //
            string databaseFilePath = Path.Combine(databaseDirectory, $"{nodeId}.db");

            // create the node database connection string and sql script path
            //
            string connectionString = BuildConnectionString(databaseFilePath);
            _scriptPath = Path.Combine(AppContext.BaseDirectory, _nodeDbScript);
                                   
            // init database
            DatabaseExecutor dbExecutor = new DatabaseExecutor(connectionString);
            InitDatabase(dbExecutor);

            // initialize the database tables and inject executer
            //
            _pendingMessages = new PendingMessagesTable(dbExecutor);
            _forwardedMessages = new ForwardedMessagesTable(dbExecutor);
            _locationsTable = new LocationsTable(dbExecutor);
            _woundedEvents = new WoundedEventsTable(dbExecutor);
            _securityState = new SecurityStateTable(dbExecutor);
        }


        // --- helper methods ---

        // helper to read all text from the database sql script
        //
        private string ReadScript() => File.ReadAllText(_scriptPath);

        /// <summary>
        /// Builds a conncetion string to a provided database file path
        /// </summary>
        /// <param name="databaseFilePath">The provided path to the database file</param>
        /// <returns>The connection string to the database file</returns>
        private static string BuildConnectionString(string databaseFilePath)
        {
            var connectionStrBuilder = new SqliteConnectionStringBuilder
            {
                // set the source as the node's db file
                DataSource = databaseFilePath,

                // opens the file for reading and writng. creates new one if not exists                
                Mode = SqliteOpenMode.ReadWriteCreate,

                // Note: pooling = keep the sqlite connection open in an internal pool
                // istead of re-opening the file every time
                Pooling = true
            };
            return connectionStrBuilder.ConnectionString;
        }

        // initializes the database by running the sql script
        //
        private void InitDatabase(DatabaseExecutor dbExecutor)
        {
            // connect to the db file
            //
            using (SqliteConnection sqliteConnection = dbExecutor.OpenConnection())
            {
                // initialization wal mode command
                //
                using (SqliteCommand command = sqliteConnection.CreateCommand())
                {
                    command.CommandText = "PRAGMA journal_mode = WAL;";
                    command.ExecuteNonQuery();
                }
                
                string sqlScript = ReadScript(); // read all of the database sql script

                // create sqlite command and execute the sql script
                //
                using (SqliteCommand command = sqliteConnection.CreateCommand())
                {
                    command.CommandText = sqlScript;
                    command.ExecuteNonQuery();
                }
            }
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
