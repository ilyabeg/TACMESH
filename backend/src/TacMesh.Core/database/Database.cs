using Microsoft.Data.Sqlite;

namespace TacMesh.Core.database;

public abstract class Database
{
    /// <summary>
    /// The database script file path
    /// </summary>
    private readonly string _dbScriptPath;

    /// <summary>
    /// Database Executor for query executing in the database tables
    /// </summary>
    protected DatabaseExecutor DatabaseExecutor { get; private set; }

    /// <summary>
    /// The constant databases directory name
    /// </summary>
    protected const string DatabasesDirectory = "databases";

    // parent constructor
    protected Database(string databaseName, string scriptPath)
    {
        if (string.IsNullOrWhiteSpace(databaseName))
            throw new ArgumentException(message: "[Database] Database name must not be null or whitespace!");

        _dbScriptPath = scriptPath;

        // create the databases directory at runtime in the bin directory
        //
        string databaseDirectory = Path.Combine(AppContext.BaseDirectory, DatabasesDirectory);
        Directory.CreateDirectory(databaseDirectory);

        // create the database db file path inside the databases directory
        //
        string databaseFilePath = Path.Combine(databaseDirectory, $"{databaseName}.db");

        // create the database connection string and sql script path
        //
        string connectionString = BuildConnectionString(databaseFilePath);

        // init database
        DatabaseExecutor = new DatabaseExecutor(connectionString);
        InitDatabase();
    }

    // --- helper methods ---

    // helper to read all text from the database sql script
    //
    private string ReadScript() => File.ReadAllText(_dbScriptPath);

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
    private void InitDatabase()
    {
        // connect to the db file
        //
        using (SqliteConnection sqliteConnection = DatabaseExecutor.OpenConnection())
        {
            // initialization wal mode command
            //
            using (SqliteCommand command = sqliteConnection.CreateCommand())
            {
                // init database with WAL mode on
                //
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
}
