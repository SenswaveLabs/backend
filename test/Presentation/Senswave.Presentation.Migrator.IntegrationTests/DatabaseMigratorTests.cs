using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Npgsql;
using Senswave.Homes.Infrastructure;
using Senswave.Infrastructure.Persistence;
using Senswave.Users.Infrastructure;
using System.Globalization;
using Xunit;

namespace Senswave.Presentation.Migrator.IntegrationTests;

[Trait("Collection", "IntegrationTests")]
public class DatabaseMigratorTests(MigratorDatabaseFixture fixture) : IClassFixture<MigratorDatabaseFixture>
{
    private const string OlderUsersMigration = "20251129081214_RemovedUser";
    private const string OlderHomesMigration = "20250706122426_HomesFix";

    private const string HasNewUsersColumn =
        "SELECT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'AspNetUsers' AND column_name = 'LastActiveAtUtc')";

    private const string HasJack = """SELECT EXISTS (SELECT 1 FROM "Users"."AspNetRoles" WHERE "Name" = 'jack')""";

    private const string AppliedMigrations = """SELECT count(*) FROM "__EFMigrationsHistory" """;

    private readonly PostgreSqlOptions _options = new()
    {
        Host = fixture.GetHostname(),
        Port = fixture.GetPort().ToString(CultureInfo.InvariantCulture),
        Username = fixture.GetUsername(),
        Password = fixture.GetPassword(),
        Database = $"Migrator{Guid.NewGuid():N}"
    };

    private string Copy => $"{_options.Database}_next";

    private string Backup => $"{_options.Database}_backup";

    [Fact]
    public async Task CreatesAndMigratesAMissingDatabase()
    {
        // Act
        await Migrate();

        // Assert
        var schemas = await Read<long>(
            _options.Database,
            "SELECT count(*) FROM information_schema.schemata WHERE schema_name IN ('Users', 'Homes', 'DataSources', 'Devices', 'Automations')");

        Assert.Equal(5, schemas);
        Assert.Equal(2, await Read<long>(_options.Database, """SELECT count(*) FROM "Users"."AspNetRoles" WHERE "Name" IN ('admin', 'user')"""));
        Assert.True(await Read<bool>(_options.Database, HasNewUsersColumn));
        Assert.False(await Exists(Copy));
    }

    [Fact]
    public async Task DoesNothingWithoutPendingMigrations()
    {
        // Arrange
        await Migrate();
        var before = await GetOid();

        // Act
        await Migrate();

        // Assert
        Assert.Equal(before, await GetOid());
    }

    [Fact]
    public async Task KeepsTheDataAndABackupOfTheOldVersion()
    {
        // Arrange
        await CreateOlderVersion();

        // Act
        await Migrate();

        // Assert
        Assert.True(await Read<bool>(_options.Database, HasNewUsersColumn));
        Assert.True(await Read<bool>(_options.Database, HasJack));

        Assert.False(await Read<bool>("postgres", $"SELECT datallowconn FROM pg_database WHERE datname = '{Backup}'"));
        await Execute("postgres", $"""ALTER DATABASE "{Backup}" ALLOW_CONNECTIONS true""");
        Assert.False(await Read<bool>(Backup, HasNewUsersColumn));
        Assert.True(await Read<bool>(Backup, HasJack));
    }

    [Fact]
    public async Task MigratesWhileTheOldVersionIsConnected()
    {
        // Arrange
        await CreateOlderVersion();
        await using var oldVersion = await Open(_options.Database);

        // Act
        await Migrate();

        // Assert
        Assert.True(await Read<bool>(_options.Database, HasNewUsersColumn));
    }

    [Fact]
    public async Task ChangesNothingWhenAMigrationFails()
    {
        // Arrange
        await CreateOlderVersion();

        // The next migration of Homes adds a constraint with this name, so it fails. The migration of
        // Users runs before it and succeeds.
        await Execute(
            _options.Database,
            """ALTER TABLE "Homes"."HomeSharingInvitation" ADD CONSTRAINT "FK_HomeSharingInvitation_Homes_HomeId" CHECK (true)""");

        var oid = await GetOid();
        var appliedMigrations = await Read<long>(_options.Database, AppliedMigrations);

        // Act
        await Assert.ThrowsAsync<PostgresException>(Migrate);

        // Assert
        Assert.Equal(oid, await GetOid());
        Assert.Equal(appliedMigrations, await Read<long>(_options.Database, AppliedMigrations));
        Assert.False(await Read<bool>(_options.Database, HasNewUsersColumn));
        Assert.True(await Read<bool>(_options.Database, HasJack));
        Assert.False(await Exists(Copy));
    }

    [Fact]
    public async Task OpensTheOldDatabaseAfterALostConnection()
    {
        // Arrange
        await CreateOlderVersion();

        // The copy gets this trigger too. The first migration then closes the other connection of the
        // migrator and fails.
        await Execute(
            _options.Database,
            """
            CREATE FUNCTION lose_connection() RETURNS event_trigger LANGUAGE plpgsql AS $$
            BEGIN
                PERFORM pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = 'postgres';
                RAISE EXCEPTION 'Connection lost.';
            END $$;
            CREATE EVENT TRIGGER lose_connection ON ddl_command_start EXECUTE FUNCTION lose_connection();
            """);

        // Act
        await Assert.ThrowsAsync<PostgresException>(Migrate);

        // Assert
        Assert.True(await Read<bool>(_options.Database, HasJack));
        Assert.False(await Exists(Copy));
    }

    [Fact]
    public async Task StopsAtOnceWhenAnotherMigratorWorks()
    {
        // Arrange
        await CreateOlderVersion();
        await using var otherMigrator = await Open("postgres");
        await using var command = new NpgsqlCommand($"SELECT pg_advisory_lock(hashtext('{_options.Database}'))", otherMigrator);
        await command.ExecuteNonQueryAsync();

        // Act
        await Assert.ThrowsAsync<InvalidOperationException>(Migrate);

        // Assert
        Assert.False(await Read<bool>(_options.Database, HasNewUsersColumn));
    }

    [Fact]
    public async Task RecoversAfterAKilledRun()
    {
        // Arrange
        await CreateOlderVersion();
        NpgsqlConnection.ClearAllPools();
        await Execute("postgres", $"""CREATE DATABASE "{Copy}" """);
        await Execute("postgres", $"""ALTER DATABASE "{_options.Database}" ALLOW_CONNECTIONS false""");

        // Act
        await Migrate();

        // Assert
        Assert.True(await Read<bool>(_options.Database, HasNewUsersColumn));
        Assert.True(await Read<bool>(_options.Database, HasJack));
        Assert.False(await Exists(Copy));
    }

    private Task Migrate() => new DatabaseMigrator(_options, NullLogger<DatabaseMigrator>.Instance).Migrate();

    /// <summary>A database without the newest migration of Users and of Homes, with one row of data.</summary>
    private async Task CreateOlderVersion()
    {
        await Migrate();

        await using var users = new UsersContext(Options.Create(_options), TimeProvider.System);
        await users.Database.MigrateAsync(OlderUsersMigration);

        await using var homes = new HomesContext(Options.Create(_options), TimeProvider.System);
        await homes.Database.MigrateAsync(OlderHomesMigration);

        await Execute(
            _options.Database,
            """INSERT INTO "Users"."AspNetRoles" ("Id", "Name", "NormalizedName") VALUES (gen_random_uuid(), 'jack', 'JACK')""");
    }

    private Task<uint> GetOid()
        => Read<uint>("postgres", $"SELECT oid FROM pg_database WHERE datname = '{_options.Database}'");

    private Task<bool> Exists(string database)
        => Read<bool>("postgres", $"SELECT EXISTS (SELECT 1 FROM pg_database WHERE datname = '{database}')");

    private async Task<T> Read<T>(string database, string sql)
    {
        await using var connection = await Open(database);
        await using var command = new NpgsqlCommand(sql, connection);

        return (T)(await command.ExecuteScalarAsync())!;
    }

    private async Task Execute(string database, string sql)
    {
        await using var connection = await Open(database);
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private async Task<NpgsqlConnection> Open(string database)
    {
        var settings = new NpgsqlConnectionStringBuilder(_options.ConnectionString) { Database = database, Pooling = false };
        var connection = new NpgsqlConnection(settings.ConnectionString);
        await connection.OpenAsync();

        return connection;
    }
}
