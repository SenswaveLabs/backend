using DotNet.Testcontainers.Containers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Api;
using Senswave.Infrastructure.Persistence;
using Senswave.TestInfrastructure.ContainerFixtures;
using Senswave.TestInfrastructure.Fixtures;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestSetup.Initializers;
using Senswave.TestInfrastructure.Fixtures.Mqtt;

namespace Senswave.TestInfrastructure.TestEnvironments.Mqtt;

public class MqttTestEnvironment : WebApplicationFactory<Program>, IAsyncLifetime
{
    internal static readonly RabbitMqContainerFixture RabbitMqFixture = new();
    internal static readonly PostgreSqlContainerFixture PostgresFixture = new();
    internal static readonly BaseEnvironmentFixture EnvironmentFixture = new();

    internal static readonly IMqttFixture MqttFixture = new HiveMqCloudContainerFixture();

    public string MqttHostname => MqttFixture.Hostname;
    public int MqttPort => MqttFixture.Port;
    public bool MqttTls => MqttFixture.UseTls;
    public string MqttVersion => MqttFixture.MqttVersion;

    public string MqttUsername => MqttFixture.MqttUsername;
    public string MqttPassword => MqttFixture.MqttPassword;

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
