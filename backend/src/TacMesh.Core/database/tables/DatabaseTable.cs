namespace TacMesh.Core.database.tables
{
    internal abstract class DatabaseTable
    {       
        // db executer to execute queries
        protected DatabaseExecutor Executor { get; private set; }

        // parent constructor
        protected DatabaseTable(DatabaseExecutor executer)
        {
            Executor = executer;
        }
    }
}
