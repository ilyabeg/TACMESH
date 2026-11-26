using Microsoft.Data.Sqlite;

namespace TacMesh.Core.database
{
    /// <summary>
    /// The only database active in the field: pending and passed messages, 
    /// encryption key state per node, position history, casualty evacuation events
    /// </summary>
    public class NodeDatabase
    {
        private readonly string _nodeId; // the source node's identifier
        private readonly string _dbDirectory; // the directory for the node databases
        private readonly string _dbFile; // the node db file
        private readonly string _connectionString; // connection string for the database
        private readonly string _scriptPath; // the node database script file path
        private const string _nodeDbScript = "node-database-script.sql"; // the node database script file name
        private const string _databasesDir = "databases"; // the constant databases directory name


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
                // read all of the sql script file
                string sqlScript = ReadScript();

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

        /// <summary>
        /// Pending Messages Table updater
        /// </summary>
        public void UpdatePendingMessages(
            Guid message_id,
            int? priority = null,
            long? ttl = null,
            int? copies_transferred = null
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
                    copies_transferred = COALESCE(@copies_transferred, copies_transferred)
                where message_id = @message_id
            """;

            // execute the query with the provided params
            // NOTE: pass in a DBNull value which is an SQL null instead of a c#
            // null ref for parameters which are null
            //
            ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@message_id", SqliteType.Blob).Value = message_id.ToByteArray();
                parameters.Add(parameterName: "@priority", SqliteType.Integer).Value = (object?)priority ?? DBNull.Value;
                parameters.Add(parameterName: "@ttl", SqliteType.Integer).Value = (object?)ttl ?? DBNull.Value;
                parameters.Add(parameterName: "@copies_transferred", SqliteType.Integer).Value = (object?)copies_transferred ?? DBNull.Value;
            });
        }

        /// <summary>
        /// Forwarded Messages Table updater
        /// </summary>
        public void UpdateForwardedMessages(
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
                update forwarded_messages
                set timestamp_ms = COALESCE(@timestamp_ms, timestamp_ms),
                    hop_count = COALESCE(@hop_count, hop_count)
                where message_id = @message_id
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
        /// Locations Table updater
        /// </summary>
        public void UpdateLocations(
            string source_id,
            double? location_x = null,
            double? location_y = null,
            byte[]? digital_signature = null
        )
        {
            if (string.IsNullOrWhiteSpace(source_id))
                throw new ArgumentException(message: "[NodeDatabase] source_id must not be null!");

            // build the update query
            //
            string query = """
                update locations
                set location_x = COALESCE(@location_x, location_x),
                    location_y = COALESCE(@location_y, location_y),
                    digital_signature = COALESCE(@digital_signature, digital_signature)
                where source_id = @source_id
            """;

            // execute the query with the provided params
            //
            ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@source_id", SqliteType.Text).Value = source_id;
                parameters.Add(parameterName: "@location_x", SqliteType.Real).Value = (object?)location_x ?? DBNull.Value;
                parameters.Add(parameterName: "@location_y", SqliteType.Real).Value = (object?)location_y ?? DBNull.Value;
                parameters.Add(parameterName: "@digital_signature", SqliteType.Blob).Value = (object?)digital_signature ?? DBNull.Value;
            });
        }

        /// <summary>
        /// Wounded Events Table updater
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
        /// Security State Table updater
        /// </summary>
        public void UpdateSecurityState(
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
                update security_state
                set key_state = COALESCE(@key_state, key_state),
                    sender_counter = COALESCE(@sender_counter, sender_counter)
                where node_id = @node_id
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

        // --- Query execution helper ---

        /// <summary>
        /// Helper method to open a connection to the node's database and execute
        /// a command query using the provided sqlite parameter collection func
        /// </summary>
        /// <param name="query">The query to execute</param>
        /// <param name="addParams">The paramaters collection provided for the query</param>
        /// <returns>The amount of rows updated</returns>
        private int ExecuteQuery(string query, Action<SqliteParameterCollection> addParams)
        {
            // open a connection to the node's database
            //
            using SqliteConnection connection = OpenConnection();
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = query; // add the query to the command

            // add parameters and execute
            //
            addParams(command.Parameters);
            return command.ExecuteNonQuery();
        }
    }
}
