using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Senswave.TestInfrastructure.Fixtures;
using MassTransit;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Senswave.Infrastructure.Persistence;
using Senswave.Api;
using Xunit;
using DotNet.Testcontainers.Containers;
using Senswave.TestInfrastructure.TestFixtures;

namespace Senswave.TestInfrastructure.TestEnvironments.Base;

public class BaseTestEnvironment : WebApplicationFactory<Program>, IAsyncLifetime
{
    private static readonly PostgreSqlContainerFixture postgresFixture = new();
    private static readonly RabbitMqContainerFixture rabbitMqFixture = new();
    private static readonly BaseEnvironmentFixture environmentFixture = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            ReplacePostgreSql(services);
            ReplaceRabbitMqBus(services);
        });
    }

    private static void ReplaceRabbitMqBus(IServiceCollection services)
    {
        var connectionString = rabbitMqFixture.Container.GetConnectionString();

        services.AddMassTransitTestHarness(bus =>
        {
            bus.SetKebabCaseEndpointNameFormatter();

            bus.UsingRabbitMq((context, config) =>
            {
                config.Host(new Uri(connectionString), host =>
                {
                    host.Username(RabbitMqContainerFixture.Username);
                    host.Password(RabbitMqContainerFixture.Password);
                });
                config.ConfigureEndpoints(context);
            });
        });
    }
    private static void ReplacePostgreSql(IServiceCollection services)
    {
        services.Configure<PostgreSqlOptions>(options =>
        {
            options.Host = "localhost";
            options.Port = postgresFixture.Container.GetMappedPublicPort(5432).ToString();
            options.Username = postgresFixture.Username;
            options.Password = postgresFixture.Password;
            options.Database = postgresFixture.Database;
        });
    }

    public async Task InitializeAsync()
    {
        await postgresFixture.InitializeAsync();
        await rabbitMqFixture.InitializeAsync();

        if (postgresFixture.Container.State != TestcontainersStates.Running)
        {
            throw new InvalidOperationException("PostgreSQL container is not running.");
        }

        if (rabbitMqFixture.Container.State != TestcontainersStates.Running)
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
