using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Senswave.TestInfrastructure.Fixtures;
using MassTransit;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Senswave.Infrastructure.Persistence;
using Senswave.Api;
using Senswave.Homes.Infrastructure.Homes.Consumers.HomeOwner;
using Xunit;
using DotNet.Testcontainers.Containers;

namespace Senswave.TestInfrastructure;

public class TestApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private static readonly PostgreSqlContainerFixture postgresFixture = new();
    private static readonly RabbitMqContainerFixture rabbitMqFixture = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            ReplacePostgreSqlOptions(services);
            ReplaceRabbitMqBus(services);
        });

        Environment.SetEnvironmentVariable("Seed__Enabled", "true");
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
                    host.Username(rabbitMqFixture.Username);
                    host.Password(rabbitMqFixture.Password);
                });
                config.ConfigureEndpoints(context);
            });
        });
    }
    private static void ReplacePostgreSqlOptions(IServiceCollection services)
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
    }

    public new Task DisposeAsync()
    {
        return Task.CompletedTask;
    }
}
