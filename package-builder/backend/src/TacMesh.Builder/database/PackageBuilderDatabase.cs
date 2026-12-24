using TacMesh.Builder.database.tables;
using TacMesh.Core.database;

namespace TacMesh.Builder.database;

public class PackageBuilderDatabase : Database
{
    // cnostant builder sql script name
    private const string _scriptName = "builder-database-script.sql";

    // database tables
    private readonly RolesTable _rolesTable;
    private readonly PermissionsTable _permissionsTable;
    private readonly RolesPermissionsTable _rolesPermissionsTable;
    private readonly UsersTable _usersTable;
    private readonly PackagesTable _packagesTable;
    private readonly PackagesUsersTable _packagesUsersTable;

    // constructor
    public PackageBuilderDatabase(string databaseName) : base(
        databaseName,
        Path.Combine(AppContext.BaseDirectory, _scriptName)
    )
    {
        // initialize the database tables and inject executer
        //
        _rolesTable = new RolesTable(DatabaseExecutor);
        _permissionsTable = new PermissionsTable(DatabaseExecutor);
        _rolesPermissionsTable = new RolesPermissionsTable(DatabaseExecutor);
        _usersTable = new UsersTable(DatabaseExecutor);
        _packagesTable = new PackagesTable(DatabaseExecutor);
        _packagesUsersTable = new PackagesUsersTable(DatabaseExecutor);
    }

    // --- database tables methods ---


}
