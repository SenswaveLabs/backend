using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Api;
using Senswave.Api.RateLimiters;
using Senswave.Automations.Domain.Options;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using Senswave.Devices.Domain.Devices.Options;
using Senswave.Homes.Domain;
using Senswave.Infrastructure.Persistence;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.Fixtures.Database;
using Senswave.TestInfrastructure.Fixtures.MessageBus;
using Senswave.TestInfrastructure.Fixtures.Mqtt;
using Senswave.TestInfrastructure.Fixtures.Time;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.TestSetup.Initializers;

namespace Senswave.TestInfrastructure.TestEnvironments.Mqtt;

public class MqttTestEnvironment : WebApplicationFactory<Program>, IAsyncLifetime
{
    private static readonly SemaphoreSlim Synchronizer = new(1, 1);

    private string _virtualHost = string.Empty;

#if TESTS
    internal static readonly IDatabase Database = new PostgreSqlFixture("SenswaveMqttEndTests");
    internal static readonly IMessageBus MessageBus = new RabbitMqFixture();
#else
    internal static readonly IDatabase Database = new PostgreSqlContainerFixture("SenswaveMqttEndTests");
    internal static readonly IMessageBus MessageBus = new RabbitMqContainerFixture();
#endif

    static MqttTestEnvironment()
    {
        TestHostDefaults.Apply();
    }

    internal static readonly IMqttFixture MqttFixture = new MosquittoContainerFixture();

    public IMqttFixture GetMqttProvider() => MqttFixture;

    public TestTimeProvider Time { get; } = new();

    #region Options

    public static AutomationOptions AutomationOptions => new()
    {
        Limits = new()
        {
            AutomationsPerHome = 16,
            TriggerCooldownSeconds = 30,
            RunsPerAutomationPerDay = 3,
            RunsPerHomePerDay = 4
        }
    };

    public static DevicesOptions DevicesOptions => new()
    {
        Limits = new()
        {
            DevicesPerHome = 100,
            DashboardsPerDevice = 4,
            OperationsPerDevice = 100,
            OperationValuesPerOperation = 4
        }
    };

    public static readonly BrokerOptions BrokerOptions = new()
    {
        Limits = new()
        {
            Brokers = 10000
        }
    };

    public static readonly HomeModuleOptions HomeOptions = new()
    {
        Limits = new()
        {
            Homes = 10000,
            RoomsPerHome = 10000,
            UsersPerHome = 10000
        }
    };

    public static readonly RateLimitersOptions RateLimitersOptions = new()
    {
        Module = new()
        {
            TokenLimit = 100,
            TokensPerPeriod = 100,
            ReplenishmentPeriod = TimeSpan.FromSeconds(1)
        },
        Auth = new()
        {
            TokenLimit = 100,
            TokensPerPeriod = 100,
            ReplenishmentPeriod = TimeSpan.FromSeconds(1)
        },
        Public = new()
        {
            TokenLimit = 100,
            TokensPerPeriod = 100,
            ReplenishmentPeriod = TimeSpan.FromSeconds(1)
        }
    };

    #endregion

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.ReplaceRabbitMqBus(MessageBus, _virtualHost);
            services.ReplacePostgreSql(Database);

            services.ReplaceOptions(BrokerOptions);
            services.ReplaceOptions(HomeOptions);
            services.ReplaceOptions(DevicesOptions);
            services.ReplaceOptions(AutomationOptions);
            services.ReplaceService<TimeProvider>(Time);

            services.ReplaceOptions(RateLimitersOptions);
        });
    }

    public async Task InitializeAsync()
    {
        await Synchronizer.WaitAsync();

        try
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

            // Created before the host starts: ConfigureWebHost reads it when Services is first used.
            _virtualHost = await MessageBus.CreateVirtualHostAsync();

            using var scope = Services.CreateScope();

            var databaseContextInitializer = scope.ServiceProvider.GetRequiredService<DatabaseContextInitializer>();
            await databaseContextInitializer.Initialize(CancellationToken.None);

            var userInitializer = new TestUsersInitializer(scope);
            await userInitializer.InitializeUsers();
        }
        finally
        {
            Synchronizer.Release();
        }
    }

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();

        if (_virtualHost.Length > 0)
            await MessageBus.DeleteVirtualHostAsync(_virtualHost);
    }
}
