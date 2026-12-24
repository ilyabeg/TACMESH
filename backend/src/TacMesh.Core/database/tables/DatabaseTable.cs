namespace TacMesh.Core.database.tables
{
    public abstract class DatabaseTable
    {
        // db executer to execute queries
        protected DatabaseExecutor Executor { get; private set; }

        // parent constructor
        protected DatabaseTable(DatabaseExecutor executor)
        {
            Executor = executor;
        }
    }
}
