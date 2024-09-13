using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Senswave.Infrastructure.Persistence;
using Senswave.Api;
using DotNet.Testcontainers.Containers;
using Senswave.TestInfrastructure.Fixtures;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestSetup.Initializers;
using Senswave.TestInfrastructure.Fixtures.Postgres;
using Senswave.TestInfrastructure.Fixtures.RabbitMq;

namespace Senswave.TestInfrastructure.TestEnvironments.Base;

public class BaseTestEnvironment : WebApplicationFactory<Program>, IAsyncLifetime
{

    internal static readonly BaseEnvironmentFixture EnvironmentFixture = new();
    internal static readonly PostgreSqlContainerFixture PostgresFixture = new();
    internal static readonly RabbitMqContainerFixture RabbitMqFixture = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.ReplaceRabbitMqBus(RabbitMqFixture);
            services.ReplacePostgreSql(PostgresFixture);
        });
    }

    public async Task InitializeAsync()
    {
        await PostgresFixture.InitializeAsync();
        await RabbitMqFixture.InitializeAsync();

        if (PostgresFixture.Container.State != TestcontainersStates.Running)
        {
            throw new InvalidOperationException("PostgreSQL container is not running.");
        }

        if (RabbitMqFixture.Container.State != TestcontainersStates.Running)
        {
            throw new InvalidOperationException("RqbbitMq container is not running.");
        }

        using var scope = Services.CreateScope();

        var databaseContextInitializer = scope.ServiceProvider.GetRequiredService<DatabaseContextInitializer>();
        await databaseContextInitializer.Initialize(CancellationToken.None);

        var userInitializer = new TestUsersInitializer(scope);
        await userInitializer.InitializeUsers();
    }

    public new Task DisposeAsync()
    {
        return Task.CompletedTask;
    }
}
