using Microsoft.Data.Sqlite;
using System.Data;

namespace TacMesh.Core.database
{
    /// <summary>
    /// The only database active in the field: pending and passed messages, 
    /// encryption key state per node, position history, casualty evacuation events
    /// </summary>
    public class NodeDatabase
    {
        public const int DEFAULT_COPIES_TRANSFERRED = 0; // default copies transferred value for new pending messages

        private readonly string _nodeId; // the source node's identifier
        private readonly string _dbDirectory; // the directory for the node databases
        private readonly string _dbFile; // the node db file
        private readonly string _connectionString; // connection string for the database
        private readonly string _scriptPath; // the node database script file path
        private const string _nodeDbScript = "node-database-script.sql"; // the node database script file name
        private const string _databasesDir = "databases"; // the constant databases directory name
        private readonly object _writeLock = new object(); // write lock to allow one writer thread at a time


        // constructor
        public NodeDatabase(string nodeId)
        {
            if (string.IsNullOrWhiteSpace(nodeId)) 
                throw new ArgumentException(message: "[NodeDatabase] nodeId must not be null!");

            // create the databases directory at runtime in the Engine bin directory
            //
            _dbDirectory = Path.Combine(AppContext.BaseDirectory, _databasesDir);
            Directory.CreateDirectory(_dbDirectory);

            // create the node database db file path inside the databases directory
            //
            _nodeId = nodeId;
            _dbFile = Path.Combine(_dbDirectory, $"{_nodeId}.db");

            // create the node database connection string
            //
            var connectionStrBuilder = new SqliteConnectionStringBuilder
            {
                // set the source as the node's db file
                DataSource = _dbFile,

                // opens the file for reading and writng. creates new one if not exists                
                Mode = SqliteOpenMode.ReadWriteCreate,

                // Note: pooling = keep the sqlite connection open in an internal pool
                // istead of re-opening the file every time
                Pooling = true
            };
            _connectionString = connectionStrBuilder.ConnectionString;

            // create the database sql script path
            //
            _scriptPath = Path.Combine(AppContext.BaseDirectory, _nodeDbScript);
                       
            InitDatabase(); // initialize the database for this specific node instance
        }

        
        // --- helper methods ---

        // helper to read all text from the database sql script
        //
        private string ReadScript() => File.ReadAllText(_scriptPath);

        // opens the database using the connection string
        //
        private SqliteConnection OpenConnection()
        {
            // open and return the db file (creates new one automatically if doesn't exist)
            //
            SqliteConnection connection = new SqliteConnection(_connectionString);
            connection.Open();

            // configure the wal settings on every new connection to the database
            // because these setting aren't saved in the db file and reset every 
            // time the connection closes
            //
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                PRAGMA synchronous = NORMAL; -- forces writing to disk on WAL mode checkpoints
                PRAGMA busy_timeout = 5000; -- makes blocked writer threads wait up to 5 secs
            """;

            // execute the connection configuration command
            // and return the connection object
            //
            command.ExecuteNonQuery();
            return connection;
        }

        // initializes the database by running the sql script
        //
        private void InitDatabase()
        {
            // connect to the db file
            //
            using (SqliteConnection sqliteConnection = OpenConnection())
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
        public void InsertIntoPendingMessages(
            Guid message_id,
            int priority,
            long ttl,
            DateTime created_ms,
            int copies_transferred,
            byte[] raw_packet
        )
        {
            if (message_id == Guid.Empty || raw_packet == null)
                throw new ArgumentException(message: "[NodeDatabase] message_id and pacjet bytes must not be empty!");

            // build the update command query
            //
            string query = """
                insert into pending_messages (message_id, priority, ttl, created_ms, copies_transferred, raw_packet)
                values (
                    @message_id,
                    @priority,
                    @ttl,
                    @created_ms,
                    @copies_transferred,
                    @raw_packet
                )
            """;

            // convert timestamp to unix epoch time in ms
            //
            object time_ms = new DateTimeOffset(created_ms).ToUnixTimeMilliseconds();

            // execute the query with the provided params
            //
            ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@message_id", SqliteType.Blob).Value = message_id.ToByteArray();
                parameters.Add(parameterName: "@priority", SqliteType.Integer).Value = priority;
                parameters.Add(parameterName: "@ttl", SqliteType.Integer).Value = ttl;
                parameters.Add(parameterName: "@created_ms", SqliteType.Integer).Value = time_ms;
                parameters.Add(parameterName: "@copies_transferred", SqliteType.Integer).Value = copies_transferred;
                parameters.Add(parameterName: "@raw_packet", SqliteType.Blob).Value = raw_packet;
            });
        }

        /// <summary>
        /// Pending Messages Table updater. updates and exisisting row in the table
        /// using the provided parameters.
        /// </summary>
        public void UpdatePendingMessages(
            Guid message_id,
            int? priority = null,
            long? ttl = null,
            DateTime? created_ms = null,
            int? copies_transferred = null,
            byte[]? raw_packet = null
        )
        {
            if (message_id == Guid.Empty)
                throw new ArgumentException(message: "[NodeDatabase] message_id must not be empty!");

            // build the update command query
            // NOTE: COALESCE(param1, param2,...) returns the first param which
            // is not null, meaning if a parameter was not provided, it keeps the 
            // original field value
            //
            string query = """
                update pending_messages
                set priority = COALESCE(@priority, priority),
                    ttl = COALESCE(@ttl, ttl),
                    created_ms = COALESCE(@created_ms, created_ms),
                    copies_transferred = COALESCE(@copies_transferred, copies_transferred),
                    raw_packet = COALESCE(@raw_packet, raw_packet)
                where message_id = @message_id
            """;

            // convert timestamp to unix epoch time in ms
            //
            object time_ms = (created_ms == null) ? 
                DBNull.Value : 
                new DateTimeOffset((DateTime)created_ms).ToUnixTimeMilliseconds();

            // execute the query with the provided params
            // NOTE: pass in a DBNull value which is an SQL null instead of a c#
            // null ref for parameters which are null
            //
            ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@message_id", SqliteType.Blob).Value = message_id.ToByteArray();
                parameters.Add(parameterName: "@priority", SqliteType.Integer).Value = (object?)priority ?? DBNull.Value;
                parameters.Add(parameterName: "@ttl", SqliteType.Integer).Value = (object?)ttl ?? DBNull.Value;
                parameters.Add(parameterName: "@created_ms", SqliteType.Integer).Value = (object?)time_ms ?? DBNull.Value;
                parameters.Add(parameterName: "@copies_transferred", SqliteType.Integer).Value = (object?)copies_transferred ?? DBNull.Value;
                parameters.Add(parameterName: "@raw_packet", SqliteType.Blob).Value = (object?)raw_packet ?? DBNull.Value;

            });
        }

        /// <summary>
        /// Increments the copies transferred count for a specific pending message if it exists.
        /// If the message does not exist, safely changes 0 rows.
        /// </summary>
        /// <param name="message_id">The message ID for which to increment copies transferred</param>
        public void IncCopiesTransferred(Guid message_id)
        {
            if (message_id == Guid.Empty)
                throw new ArgumentException(message: "[NodeDatabase] message_id must not be empty!");

            // build the update command query
            //
            string query = """
                update pending_messages
                set copies_transferred = copies_transferred + 1
                where message_id = @message_id
            """;

            // execute the query with the provided params
            //
            ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@message_id", SqliteType.Blob).Value = message_id.ToByteArray();
            });
        }

        /// <summary>
        /// Pending Message deleter. deletes a row from the pending messages tables
        /// based on the provided message id.
        /// </summary>
        /// <param name="message_id">The message id row to remove from the table</param>
        public void DeletePendingMessage(Guid message_id)
        {
            if (message_id == Guid.Empty)
                throw new ArgumentException(message: "[NodeDatabase] message_id must not be empty!");

            // build the delete command query
            //
            string query = """
                delete from pending_messages                
                where message_id = @message_id
            """;

            // execute the query with the provided message id
            //
            ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@message_id", SqliteType.Blob).Value = message_id.ToByteArray();
            });
        }

        /// <summary>
        /// Reads all of the pending messages records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<PendingMessageRecord> ReadPendingMessages()
        {
            string query = """
                select message_id, priority, ttl, created_ms, copies_transferred, raw_packet
                from pending_messages 
            """;

            // field identifiers to access specific colunm values
            //
            string id = nameof(PendingMessageRecord.Message_id);
            string priority = nameof(PendingMessageRecord.Priority);
            string ttl = nameof(PendingMessageRecord.Ttl);
            string created_ms = nameof(PendingMessageRecord.Created_ms);
            string copies = nameof(PendingMessageRecord.Copies_transferred);
            string packet = nameof(PendingMessageRecord.Raw_packet);

            // attach lambda to read the specific field values
            // using the provided reader from the reader helper method
            //
            return Select(query, (reader) => new PendingMessageRecord(
                Message_id: new Guid(reader.GetFieldValue<byte[]>(id)),
                Priority: reader.GetInt32(priority),
                Ttl: reader.GetInt64(ttl),
                Created_ms: DateTimeOffset.FromUnixTimeMilliseconds(reader.GetInt64(created_ms)).LocalDateTime,
                Copies_transferred: reader.GetInt32(copies),
                Raw_packet: reader.GetFieldValue<byte[]>(packet) 
            ));
        }


        // --- Forwarded Messages ---

        /// <summary>
        /// Forwarded Messages Table updater. Inserts a new forwarded message row if the 
        /// message_id does not exist in the table yet. Otherwise, updates the existing
        /// row using the provided parameters.
        /// </summary>
        public void AddOrUpdateForwardedMessages(
            Guid message_id,
            DateTime? timestamp_ms = null,
            byte? hop_count = null
        )
        {
            if (message_id == Guid.Empty)
                throw new ArgumentException(message: "[NodeDatabase] message_id must not be empty!");

            // build the update query
            //
            string query = """
             insert into forwarded_messages (message_id, timestamp_ms, hop_count)
                values (
                    @message_id, 
                    COALESCE(@timestamp_ms, 0), -- defaults to 0 if unprovided timestamp on INSERT
                    COALESCE(@hop_count, 0) -- defaults to 0 if unprovided hop count on INSERT
                )
                on conflict (message_id)
                do update set -- runs only if INSERT failed
                    timestamp_ms = COALESCE(@timestamp_ms , timestamp_ms),
                    hop_count = COALESCE(@hop_count , hop_count)
            """;

            // convert timestamp to unix epoch time in ms
            //
            object time_ms = (timestamp_ms == null)
                ? DBNull.Value
                : new DateTimeOffset((DateTime)timestamp_ms).ToUnixTimeMilliseconds();

            // execute the query with the provided params
            //
            ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@message_id", SqliteType.Blob).Value = message_id.ToByteArray();
                parameters.Add(parameterName: "@timestamp_ms", SqliteType.Integer).Value = time_ms;
                parameters.Add(parameterName: "@hop_count", SqliteType.Integer).Value = (object?)hop_count ?? DBNull.Value;

            });
        }

        /// <summary>
        /// Reads all of the forwarded messages records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<ForwardedMessageRecord> ReadForwardedMessages()
        {
            string query = """
                select message_id, timestamp_ms, hop_count
                from forwarded_messages 
            """;

            // field identifiers to access specific colunm values
            //
            string id = nameof(ForwardedMessageRecord.Message_id);
            string timestamp = nameof(ForwardedMessageRecord.Timestamp_ms);
            string hop = nameof(ForwardedMessageRecord.Hop_count);

            // attach lambda to read the specific field values
            // using the provided reader from the reader helper method
            //
            return Select(query, (reader) => new ForwardedMessageRecord(
                Message_id: new Guid(reader.GetFieldValue<byte[]>(id)),
                Timestamp_ms: DateTimeOffset.FromUnixTimeMilliseconds(reader.GetInt64(timestamp)).LocalDateTime,
                Hop_count: reader.GetByte(hop)
            ));
        }


        // --- Locations ---

        /// <summary>
        /// Locations Table updater. Inserts a new location report row if the 
        /// source_id does not exist in the table yet. Otherwise, updates the existing
        /// row using the provided parameters.
        /// </summary>
        public void AddOrUpdateLocations(
            string source_id,
            byte[] digital_signature,
            double? location_x = null,
            double? location_y = null
        )
        {
            if (string.IsNullOrWhiteSpace(source_id) || digital_signature == null)
                throw new ArgumentException(message: "[NodeDatabase] source_id and signature must not be null!");

            // build the update query
            //
            string query = """
            insert into locations (source_id, location_x, location_y, digital_signature)
                values (
                    @source_id, 
                    COALESCE(@location_x, 0), -- defaults to 0 if unprovided location on INSERT
                    COALESCE(@location_y, 0), -- defaults to 0 if unprovided location on INSERT
                    @digital_signature
                )
                on conflict (source_id)
                do update set -- runs only if INSERT failed
                    location_x = COALESCE(@location_x , location_x),
                    location_y = COALESCE(@location_y , location_y),
                    digital_signature = COALESCE(@digital_signature , digital_signature)
            """;

            // execute the query with the provided params
            //
            ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@source_id", SqliteType.Text).Value = source_id;
                parameters.Add(parameterName: "@location_x", SqliteType.Real).Value = (object?)location_x ?? DBNull.Value;
                parameters.Add(parameterName: "@location_y", SqliteType.Real).Value = (object?)location_y ?? DBNull.Value;
                parameters.Add(parameterName: "@digital_signature", SqliteType.Blob).Value = digital_signature;
            });
        }

        /// <summary>
        /// Reads all of the location records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<LocationRecord> ReadLocations()
        {
            string query = """
                select source_id, location_x, location_y, digital_signature
                from locations 
            """;

            // field identifiers to access specific colunm values
            //
            string id = nameof(LocationRecord.Source_id);
            string x = nameof(LocationRecord.Location_x);
            string y = nameof(LocationRecord.Location_y);
            string sig = nameof(LocationRecord.Digital_signature);

            // attach lambda to read the specific field values
            // using the provided reader from the reader helper method
            //
            return Select(query, (reader) => new LocationRecord(
                Source_id: reader.GetString(id),
                Location_x: reader.GetDouble(x),
                Location_y: reader.GetDouble(y),
                Digital_signature: reader.GetFieldValue<byte[]>(sig)
            ));
        }


        // --- Wounded Events ---

        /// <summary>
        /// Wounded Events Table inserter. Inserts a new row into the wounded events
        /// table using the provided parameters.
        /// </summary>
        public void InsertIntoWoundedEvents(
            int event_id,
            double location_x,
            double location_y,
            int urgency_level,
            DateTime timestamp_ms,
            byte[]? chosen_route = null // chosen route may be null
        )
        {
            // build the update query
            //
            string query = """
                insert into wounded_events (
                    event_id,
                    location_x,
                    location_y,
                    urgency_level,
                    timestamp_ms,
                    chosen_route
                )
                values (
                    @event_id,
                    @location_x,
                    @location_y,
                    @urgency_level,
                    @timestamp_ms,
                    @chosen_route
                )
            """;

            // convert timestamp to unix epoch time in ms
            //
            object time_ms = new DateTimeOffset(timestamp_ms).ToUnixTimeMilliseconds();

            // execute the query with the provided params
            //
            ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@event_id", SqliteType.Integer).Value = event_id;
                parameters.Add(parameterName: "@location_x", SqliteType.Real).Value = location_x;
                parameters.Add(parameterName: "@location_y", SqliteType.Real).Value = location_y;
                parameters.Add(parameterName: "@urgency_level", SqliteType.Integer).Value = urgency_level;
                parameters.Add(parameterName: "@timestamp_ms", SqliteType.Integer).Value = time_ms;
                parameters.Add(parameterName: "@chosen_route", SqliteType.Blob).Value = (object?)chosen_route ?? DBNull.Value;
            });
        }

        /// <summary>
        /// Wounded Events Table updater. updates and exisisting row in the table
        /// using the provided parameters.
        /// </summary>
        public void UpdateWoundedEvents(
            int event_id,
            double? location_x = null,
            double? location_y = null,
            int? urgency_level = null,
            DateTime? timestamp_ms = null,
            byte[]? chosen_route = null
        )
        {
            // build the update query
            //
            string query = """
                update wounded_events
                set location_x = COALESCE(@location_x, location_x),
                    location_y = COALESCE(@location_y, location_y),
                    urgency_level = COALESCE(@urgency_level, urgency_level),
                    timestamp_ms = COALESCE(@timestamp_ms, timestamp_ms),
                    chosen_route = COALESCE(@chosen_route, chosen_route)
                where event_id = @event_id
            """;

            // convert timestamp to unix epoch time in ms
            //
            object time_ms = (timestamp_ms == null)
                ? DBNull.Value
                : new DateTimeOffset((DateTime)timestamp_ms).ToUnixTimeMilliseconds();

            // execute the query with the provided params
            //
            ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@event_id", SqliteType.Integer).Value = event_id;
                parameters.Add(parameterName: "@location_x", SqliteType.Real).Value = (object?)location_x ?? DBNull.Value;
                parameters.Add(parameterName: "@location_y", SqliteType.Real).Value = (object?)location_y ?? DBNull.Value;
                parameters.Add(parameterName: "@urgency_level", SqliteType.Integer).Value = (object?)urgency_level ?? DBNull.Value;
                parameters.Add(parameterName: "@timestamp_ms", SqliteType.Integer).Value = time_ms;
                parameters.Add(parameterName: "@chosen_route", SqliteType.Blob).Value = (object?)chosen_route ?? DBNull.Value;
            });
        }

        /// <summary>
        /// Reads all of the wounded events records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<WoundedEventRecord> ReadWoundedEvents()
        {
            string query = """
                select event_id, location_x, location_y, urgency_level, timestamp_ms, chosen_route
                from wounded_events 
            """;

            // field identifiers to access specific colunm values
            //
            string id = nameof(WoundedEventRecord.Event_id);
            string x = nameof(WoundedEventRecord.Location_x);
            string y = nameof(WoundedEventRecord.Location_y);
            string urgency = nameof(WoundedEventRecord.Urgency_level);
            string timestamp = nameof(WoundedEventRecord.Timestamp_ms);
            string route = nameof(WoundedEventRecord.Chosen_route);

            // attach lambda to read the specific field values
            // using the provided reader from the reader helper method
            //
            return Select(query, (reader) => new WoundedEventRecord(
                Event_id: reader.GetInt32(id),
                Location_x: reader.GetDouble(x),
                Location_y: reader.GetDouble(y),
                Urgency_level: reader.GetInt32(urgency),
                Timestamp_ms: DateTimeOffset.FromUnixTimeMilliseconds(reader.GetInt64(timestamp)).LocalDateTime,
                Chosen_route: reader.IsDBNull(route) ? null : reader.GetFieldValue<byte[]>(route) // ensure null if DBNull
            ));
        }


        // --- Security State ---

        /// <summary>
        /// Security State Table updater. Inserts a new security state row if the 
        /// node_id does not exist in the table yet. Otherwise, updates the existing
        /// row using the provided parameters.
        /// </summary>
        public void AddOrUpdateSecurityState(
            string node_id,
            byte[]? key_state = null,
            long? sender_counter = null
        )
        {
            if (string.IsNullOrWhiteSpace(node_id))
                throw new ArgumentException(message: "[NodeDatabase] node_id must not be null!");

            // build the update query
            //
            string query = """
                insert into security_state (node_id, key_state, sender_counter)
                values (
                    @node_id, 
                    @key_state, -- defaults to NULL value on INSERT (allowed for key state)
                    COALESCE(@sender_counter, 0) -- defaults to 0 if unprovided sender counter on INSERT
                )
                on conflict (node_id)
                do update set -- runs only if INSERT failed
                    key_state = COALESCE(@key_state, key_state),
                    sender_counter = MAX(COALESCE(@sender_counter, sender_counter), sender_counter) -- ensure max value only
            """;

            // execute the query with the provided params
            //
            ExecuteQuery(query, (parameters) => 
            {
                parameters.Add(parameterName: "@node_id", SqliteType.Text).Value = node_id;
                parameters.Add(parameterName: "@key_state", SqliteType.Blob).Value = (object?)key_state ?? DBNull.Value;
                parameters.Add(parameterName: "@sender_counter", SqliteType.Integer).Value = (object?)sender_counter ?? DBNull.Value;
            });
        }

        /// <summary>
        /// Reads all of the security state records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<SecurityStateRecord> ReadSecurityState()
        {
            string query = """
                select node_id, key_state, sender_counter
                from security_state
            """;

            // field identifiers to access specific colunm values
            //
            string id = nameof(SecurityStateRecord.Node_id);
            string key = nameof(SecurityStateRecord.Key_state);
            string sender = nameof(SecurityStateRecord.Sender_counter);

            // attach lambda to read the specific field values
            // using the provided reader from the reader helper method
            //
            return Select(query, (reader) => new SecurityStateRecord(
                Node_id: reader.GetString(id),
                Key_state: reader.IsDBNull(key) ? null : reader.GetFieldValue<byte[]>(key), // ensure null if DBNull
                Sender_counter: reader.GetInt64(sender)
            ));
        }


        // --- Query execution helper ---

        /// <summary>
        /// Helper method to open a connection to the node's database and execute
        /// a command query using the provided sqlite parameter collection func
        /// </summary>
        /// <param name="query">The query to execute</param>
        /// <param name="addParams">Non-mandatory parameters adder method to the query.</param>
        /// <returns>The amount of rows updated</returns>
        private int ExecuteQuery(string query, Action<SqliteParameterCollection>? addParams = null)
        {
            // write lock is optional but better to ensure only 1 writer thread works at
            // a time, even though WAL mode tkes care of that, just in case to 
            // prevent writer timeouts and crashes
            //
            lock (_writeLock)
            {
                // open a connection to the node's database
                //
                using SqliteConnection connection = OpenConnection();
                using SqliteCommand command = connection.CreateCommand();

                command.CommandText = query; // add the query to the command

                // add parameters if provided
                addParams?.Invoke(command.Parameters);

                // execute command
                return command.ExecuteNonQuery();
            }            
        }


        // --- Reading execution helper ---

        /// <summary>
        /// private generic helper to execute a SELECT query on the node database.
        /// selects/reads any kind of data and returns a list of the select result.
        /// no lock needed, readers can read while writers write.
        /// </summary>
        /// <typeparam name="T">The type of data to be selected</typeparam>
        /// <param name="query">The select query to run</param>
        /// <param name="mapField">Function to map between the current reader row and the field columns</param>
        /// <param name="addParams">Non-mandatory parameters adder method to the query.</param>
        /// <returns>The select query result</returns>
        private List<T> Select<T>(
            string query,
            Func<SqliteDataReader, T> mapField,
            Action<SqliteParameterCollection>? addParams = null
        )
        {
            // final select result
            List<T> result = new List<T>();

            using SqliteConnection connection = OpenConnection();
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = query; // add select query to the command

            // add parameters if provided
            addParams?.Invoke(command.Parameters);

            // execute select
            //
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read()) // .read() reads each row from the select query result
            {
                result.Add(mapField(reader));
            }
            return result;
        }
    }
}
