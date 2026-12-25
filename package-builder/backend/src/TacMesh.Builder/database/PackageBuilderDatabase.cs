using TacMesh.Builder.database.tables;
using TacMesh.Core.assets.mission_package;
using TacMesh.Core.database;

namespace TacMesh.Builder.database;

public class PackageBuilderDatabase : Database
{
    // cnostant builder sql script name
    private const string _scriptName = "builder-database-script.sql";

    /// <summary>
    /// A placeholder value for inserting a Package / User id for the database
    /// tables, since they are mandatory for the insert record but unused in the
    /// actual function because SQLite automatically inserts with a row id 
    /// for the table entry
    /// </summary>
    private const long _uselessId = -1;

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

    // --- roles table ---
    public List<RolesTableRecord> ReadRoles() => _rolesTable.Read();
    public bool DeleteFromRoles(long primaryKey) => _rolesTable.Delete(primaryKey);

    // --- permissions ---
    public List<PermissionsTableRecord> ReadPermissions() => _permissionsTable.Read();
    public bool DeleteFromPermissions(long primaryKey) => _permissionsTable.Delete(primaryKey);

    // --- roles x permissions ---
    public List<RolesPermissionsTableRecord> ReadRolesPermissions() => _rolesPermissionsTable.Read();
    public bool DeleteFromPermissions(RolesPermissionsTableRecord primaryKey) => _rolesPermissionsTable.Delete(primaryKey);

    // --- users ---
    public List<UsersTableRecord> ReadUsers() => _usersTable.Read();
    public void InsertIntoUsers(UsersTableRecord insertRecord) => _usersTable.Insert(insertRecord);
    public void DeleteFromUsers(long primaryKey) => _usersTable.Delete(primaryKey);

    /// <summary>
    /// Inserts a specific user into the database 
    /// and returns it's exact table entry id
    /// </summary>
    public long InsertIntoUsers(ForceUser user)
    {
        // insert current user
        //
        InsertIntoUsers(new UsersTableRecord(
            User_id: _uselessId,
            User_name: user.Id,
            Role_id: (long)user.Role,
            Ecdh_key: user.EcdhKey,
            Ecdsa_key: user.EcdsaKey
        ));
        // get this last inserted user id for the 
        // packages X users table
        //
        return ReadUsers().Max(u => u.User_id);
    }

    // --- packages ---
    public List<PackagesTableRecord> ReadPackages() => _packagesTable.Read();
    public void InsertIntoPackages(PackagesTableRecord insertRecord) => _packagesTable.Insert(insertRecord);
    public bool DeleteFromPackages(long primaryKey) => _packagesTable.Delete(primaryKey);

    /// <summary>
    /// Inserts a specific package into the database
    /// and returns it's exact table entry id
    /// </summary>
    public long InsertIntoPackages(MissionPackage package)
    {
        // insert into package table
        //
        InsertIntoPackages(new PackagesTableRecord(
            Package_id: _uselessId,
            Version: package.Version,
            Dem_file: package.DemFile,
            Signature: package.Signature
        ));
        // get this last inserted package id for the 
        // packages X users table
        //
        return ReadPackages().Max(pkg => pkg.Package_id);
    }

    // --- packages X users ---
    public List<PackagesUsersTableRecord> ReadPackagesUsers() => _packagesUsersTable.Read();
    public void InsertIntoPackagesUsers(PackagesUsersTableRecord insertRecord) => _packagesUsersTable.Insert(insertRecord);
    public bool DeleteFromPackagesUsers(PackagesUsersTableRecord primaryKey) => _packagesUsersTable.Delete(primaryKey);
}
