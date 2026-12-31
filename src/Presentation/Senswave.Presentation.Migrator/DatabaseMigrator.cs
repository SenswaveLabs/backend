using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;
using Senswave.Automations.Infrastructure;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.Homes.Infrastructure;
using Senswave.Infrastructure.Persistence;
using Senswave.Users.Infrastructure;

namespace Senswave.Presentation.Migrator;

/// <summary>
/// Migrates a copy of the database and then swaps the names, so a failed migration changes nothing.
/// The old database stays as a backup until the next migration. Only one migrator can run for a database: a second one fails at once.
/// </summary>
public sealed class DatabaseMigrator(PostgreSqlOptions options, ILogger<DatabaseMigrator> logger)
{
    private readonly string _database = options.Database;
    private readonly string _copy = $"{options.Database}_next";
    private readonly string _backup = $"{options.Database}_backup";

    public async Task Migrate()
    {
        await using var server = await ConnectToServer();

        await LockMigrator(server);
        await OpenOrCreateDatabase(server);

        if (!await HasPendingMigrations())
        {
            logger.LogInformation("[Database: {Database}] No pending migrations.", _database);
            return;
        }

        try
        {
            logger.LogInformation("[Database: {Database}] Copying the database.", _database);
            await CopyDatabase(server);

            logger.LogInformation("[Database: {Database}] Migrating the copy.", _database);
            await MigrateCopy();

            await SwapDatabases(server);
            logger.LogInformation("[Database: {Database}] [Backup: {Backup}] Migration finished.", _database, _backup);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "[Database: {Database}] Migration failed.", _database);

            await ReturnToOldDatabase();
            logger.LogInformation("[Database: {Database}] The old database stays in use.", _database);
            throw;
        }
    }

    // PostgreSQL releases the lock when the connection closes, also when the migrator is killed.
    private async Task LockMigrator(NpgsqlConnection server)
    {
        await using var command = new NpgsqlCommand("SELECT pg_try_advisory_lock(hashtext($1))", server);
        command.Parameters.Add(new NpgsqlParameter { Value = _database });

        if (!(bool)(await command.ExecuteScalarAsync())!)
            throw new InvalidOperationException($"Another migrator already works on the database {_database}.");
    }

    // The migration can fail because the first connection was lost, so this opens its own.
    private async Task ReturnToOldDatabase()
    {
        await using var server = await ConnectToServer();

        await Execute(server, $"""ALTER DATABASE "{_database}" ALLOW_CONNECTIONS true""");
        await Execute(server, $"""DROP DATABASE IF EXISTS "{_copy}" WITH (FORCE)""");
    }

    // A run that was killed leaves the database closed for connections.
    private async Task OpenOrCreateDatabase(NpgsqlConnection server)
    {
        await using var command = new NpgsqlCommand("SELECT EXISTS (SELECT 1 FROM pg_database WHERE datname = $1)", server);
        command.Parameters.Add(new NpgsqlParameter { Value = _database });
        var exists = (bool)(await command.ExecuteScalarAsync())!;

        await Execute(server, exists
            ? $"""ALTER DATABASE "{_database}" ALLOW_CONNECTIONS true"""
            : $"""CREATE DATABASE "{_database}" """);
    }

    private async Task<bool> HasPendingMigrations()
    {
        foreach (var context in CreateContexts(_database))
        {
            await using (context)
            {
                if ((await context.Database.GetPendingMigrationsAsync()).Any())
                    return true;
            }
        }

        return false;
    }

    // PostgreSQL copies a database only when nobody is connected to it.
    private async Task CopyDatabase(NpgsqlConnection server)
    {
        NpgsqlConnection.ClearAllPools();

        await Execute(server, $"""ALTER DATABASE "{_database}" ALLOW_CONNECTIONS false""");
        await Execute(server, $"SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = '{_database}'");
        await Execute(server, $"""DROP DATABASE IF EXISTS "{_copy}" WITH (FORCE)""");
        await Execute(server, $"""CREATE DATABASE "{_copy}" TEMPLATE "{_database}" """);
    }

    private async Task MigrateCopy()
    {
        foreach (var context in CreateContexts(_copy))
        {
            await using (context)
            {
                context.Database.SetCommandTimeout(0);
                await context.Database.MigrateAsync();
            }
        }
    }

    private async Task SwapDatabases(NpgsqlConnection server)
    {
        NpgsqlConnection.ClearAllPools();

        await Execute(server, $"""DROP DATABASE IF EXISTS "{_backup}" WITH (FORCE)""");

        await using var transaction = await server.BeginTransactionAsync();
        await Execute(server, $"""ALTER DATABASE "{_database}" RENAME TO "{_backup}" """);
        await Execute(server, $"""ALTER DATABASE "{_copy}" RENAME TO "{_database}" """);
        await transaction.CommitAsync();
    }

    private DbContext[] CreateContexts(string database)
    {
        var contextOptions = Options.Create(OptionsFor(database));

        return
        [
            new UsersContext(contextOptions, TimeProvider.System),
            new HomesContext(contextOptions, TimeProvider.System),
            new DataSourcesContext(contextOptions, TimeProvider.System),
            new DevicesContext(contextOptions, TimeProvider.System),
            new AutomationsContext(contextOptions, TimeProvider.System)
        ];
    }

    private PostgreSqlOptions OptionsFor(string database) => new()
    {
        Host = options.Host,
        Port = options.Port,
        Database = database,
        Username = options.Username,
        Password = options.Password,
        ErrorDetail = options.ErrorDetail
    };

    private async Task<NpgsqlConnection> ConnectToServer()
    {
        // A pooled connection would stay open after its dispose, and keep the lock.
        var server = new NpgsqlConnection($"{OptionsFor("postgres").ConnectionString}Pooling=false;");
        await server.OpenAsync();

        return server;
    }

    private static async Task Execute(NpgsqlConnection server, string sql)
    {
        await using var command = new NpgsqlCommand(sql, server) { CommandTimeout = 0 };
        await command.ExecuteNonQueryAsync();
    }
}
