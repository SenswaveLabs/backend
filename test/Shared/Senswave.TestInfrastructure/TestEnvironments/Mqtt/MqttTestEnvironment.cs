using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Api;
using Senswave.Infrastructure.Persistence;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestSetup.Initializers;
using Senswave.TestInfrastructure.Fixtures.Mqtt;
using Senswave.Devices.Domain.Operations.Options;
using Senswave.TestInfrastructure.Fixtures.Database;
using Senswave.TestInfrastructure.Fixtures.MessageBus;

namespace Senswave.TestInfrastructure.TestEnvironments.Mqtt;

public class MqttTestEnvironment : WebApplicationFactory<Program>, IAsyncLifetime
{
// Debug only
//  internal static readonly IDatabase Database = new PostgreSqlFixture();
//  internal static readonly IMessageBus MessageBus = new RabbitMqFixture();

    internal static readonly IDatabase Database = new PostgreSqlContainerFixture();
    internal static readonly IMessageBus MessageBus = new RabbitMqContainerFixture();


    internal static readonly IMqttFixture MqttFixture = new MosquittoContainerFixture();

#pragma warning disable CA1822 // Oznaczaj elementy członkowskie jako statyczne
    public IMqttFixture GetMqttProvider() => MqttFixture;
#pragma warning restore CA1822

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
            services.ReplaceRabbitMqBus(MessageBus);
            services.ReplacePostgreSql(Database);
            services.ReplaceOperationOptions(OperationOptions);
        });
    }

    public async Task InitializeAsync()
    {
        await Database.InitializeAsync();
        await MessageBus.InitializeAsync();
        await MqttFixture.InitializeAsync();

        if (!Database.IsWorking())
        {
            //If running locally start postgres container or change running to release
            throw new InvalidOperationException("PostgreSQL container is not running.");
        }

        if (!MessageBus.IsWorking())
        {
            //If running locally start rabbitmq container or change running to release
            throw new InvalidOperationException("RqbbitMq container is not running.");
        }

        if (!MqttFixture.IsWorking())
        {
            //If running locally start rabbitmq container or change running to release
            throw new InvalidOperationException("Mqtt container is not running.");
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
