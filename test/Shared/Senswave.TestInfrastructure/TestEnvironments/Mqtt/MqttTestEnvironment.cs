using DotNet.Testcontainers.Containers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Api;
using Senswave.Infrastructure.Persistence;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestSetup.Initializers;
using Senswave.TestInfrastructure.Fixtures.Mqtt;
using System.Diagnostics.CodeAnalysis;
using Senswave.TestInfrastructure.Fixtures.RabbitMq;
using Senswave.TestInfrastructure.Fixtures.Postgres;
using Senswave.Devices.Domain.Operations.Options;

namespace Senswave.TestInfrastructure.TestEnvironments.Mqtt;

public class MqttTestEnvironment : WebApplicationFactory<Program>, IAsyncLifetime
{
    internal static readonly RabbitMqContainerFixture RabbitMqFixture = new();
    internal static readonly PostgreSqlContainerFixture PostgresFixture = new();

    internal static readonly IMqttFixture MqttFixture = new MosquittoFixture();

    [SuppressMessage("Performance", "CA1822:Oznaczaj elementy członkowskie jako statyczne")]
    public string MqttHostname => MqttFixture.Hostname;

    [SuppressMessage("Performance", "CA1822:Oznaczaj elementy członkowskie jako statyczne")]
    public int MqttPort => MqttFixture.Port;

    [SuppressMessage("Performance", "CA1822:Oznaczaj elementy członkowskie jako statyczne")]
    public bool MqttTls => MqttFixture.UseTls;

    [SuppressMessage("Performance", "CA1822:Oznaczaj elementy członkowskie jako statyczne")]
    public string MqttVersion => MqttFixture.MqttVersion;

    [SuppressMessage("Performance", "CA1822:Oznaczaj elementy członkowskie jako statyczne")]
    public string MqttUsername => MqttFixture.MqttUsername; 
    [SuppressMessage("Performance", "CA1822:Oznaczaj elementy członkowskie jako statyczne")]
    public string MqttPassword => MqttFixture.MqttPassword;

    [SuppressMessage("Performance", "CA1822:Oznaczaj elementy członkowskie jako statyczne")]
    public IMqttFixture MqttFixutre => MqttFixture;

    #region Options

    private static OperationOptions OperationOptions => new ()
    {
        OperationValue = new ()
        {
            MaximalNumberOfValues = 4
        }
    };

    #endregion

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.ReplaceRabbitMqBus(RabbitMqFixture);
            services.ReplacePostgreSql(PostgresFixture);
            services.ReplaceOperationOptions(OperationOptions);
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
