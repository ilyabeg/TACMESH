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
                throw new ArgumentNullException(paramName: nodeId, message: "[NodeDatabase] NodeId must not be null!");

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

        // --- database methods ---

        // helper to read all text from the database sql script
        //
        private string ReadScript() => File.ReadAllText(_scriptPath);

        // opens the database through the directory
        //
        private void InitDatabase()
        {
            // connect to the db file
            //
            using (SqliteConnection sqliteConnection = new SqliteConnection(_connectionString))
            {
                // open the db file (creates new one automatically if doesn't exist)
                sqliteConnection.Open();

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

        // read


        // write

    }
}
