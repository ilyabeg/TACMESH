using Microsoft.Data.Sqlite;

namespace TacMesh.Core.database
{
    public class DatabaseExecutor
    {
        private readonly string _connectionString; // the connection string to the node database 
        private readonly object _writeLock = new object(); // write lock to allow one writer thread at a time

        // constructor
        public DatabaseExecutor(string connectionString)
        {
            _connectionString = connectionString;
        }

        // --- connection opener ---

        /// <summary>
        /// Opens a connection to the SQLite database
        /// </summary>
        /// <returns>An SQLite connection object instance</returns>
        public SqliteConnection OpenConnection()
        {
            // open and return the db file (creates new one automatically if doesn't exist)
            //
            SqliteConnection connection = new SqliteConnection(_connectionString);
            try
            {
                connection.Open(); // try to open the connection to the database

                // configure the wal settings on every new connection to the database
                // because these setting aren't saved in the db file and reset every 
                // time the connection closes
                //
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = """
                    PRAGMA synchronous = NORMAL; -- forces writing to disk on WAL mode checkpoints
                    PRAGMA busy_timeout = 5000;  -- makes blocked writer threads wait up to 5 secs
                    PRAGMA foreign_keys = ON;    -- allows foreign keys handling
                """;

                // execute the connection configuration command
                // and return the connection object
                //
                command.ExecuteNonQuery();
                return connection;
            }
            catch
            {
                // if database failed to open, dispose the connection object
                connection.Dispose();
                throw; // re-throws the caught exception. the catch is simply to dispose
            }
        }

        // --- Query execution helper ---  

        /// <summary>
        /// Helper method to open a connection to the node's database and execute
        /// a command query using the provided sqlite parameter collection func
        /// </summary>
        /// <param name="query">The query to execute</param>
        /// <param name="addParams">Non-mandatory parameters adder method to the query.</param>
        /// <returns>The amount of rows updated</returns>
        public int ExecuteQuery(string query, Action<SqliteParameterCollection>? addParams = null)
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
        /// generic helper to execute a SELECT query on the node database.
        /// selects/reads any kind of data and returns a list of the select result.
        /// no lock needed, readers can read while writers write.
        /// </summary>
        /// <typeparam name="T">The type of data to be selected</typeparam>
        /// <param name="query">The select query to run</param>
        /// <param name="mapField">Function to map between the current reader row and the field columns</param>
        /// <param name="addParams">Non-mandatory parameters adder method to the query.</param>
        /// <returns>The select query result</returns>
        public List<T> Select<T>(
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
