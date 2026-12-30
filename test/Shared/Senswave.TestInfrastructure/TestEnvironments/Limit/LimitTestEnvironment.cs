using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Domain.Options;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using Senswave.Devices.Domain.Devices.Options;
using Senswave.Homes.Domain;
using Senswave.Infrastructure.Persistence;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.Fixtures.Database;
using Senswave.TestInfrastructure.Fixtures.MessageBus;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Initializers;
using Senswave.TestInfrastructure.TestSetup.Models.Users;
using Senswave.Users.Domain.ValueObjects;

namespace Senswave.TestInfrastructure.TestEnvironments.Limit;

public class LimitTestEnvironment : WebApplicationFactory<Api.Program>, IAsyncLifetime
{
    private static readonly SemaphoreSlim Synchronizer = new(1, 1);

    private string _virtualHost = string.Empty;

#if TESTS
    internal static readonly IDatabase Database = new PostgreSqlFixture("SenswaveEndTestLimits");
    internal static readonly IMessageBus MessageBus = new RabbitMqFixture();
#else
    internal static readonly IDatabase Database = new PostgreSqlContainerFixture("SenswaveEndTestLimits");
    internal static readonly IMessageBus MessageBus = new RabbitMqContainerFixture();
#endif

    static LimitTestEnvironment()
    {
        TestHostDefaults.Apply();
        Environment.SetEnvironmentVariable("Diagnostics__Health__Port", "8080");
    }

    #region Options

    public static AutomationOptions AutomationOptions => new()
    {
        Limits = new()
        {
            AutomationsPerHome = 1,
        }
    };

    public static DevicesOptions DevicesOptions => new()
    {
        Limits = new()
        {
            DevicesPerHome = 4,
            DashboardsPerDevice = 4,
            OperationsPerDevice = 5
        }
    };

    public static readonly BrokerOptions BrokerOptions = new()
    {
        Limits = new()
        {
            Brokers = 2,
            InstanceMaxBrokerClients = 3, // kEEP IT Brokers + 1
            BrokerSubscribtions = 5
        },
        TestConnectionOnChange = false
    };

    public static readonly HomeModuleOptions HomeOptions = new()
    {
        Limits = new()
        {
            Homes = 2,
            RoomsPerHome = 2,
            UsersPerHome = 1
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

            // Tests of the rate limiter turn it on in their own host.
            services.ReplaceOptions(BaseTestEnvironment.RateLimitersOptions);
        });
    }

    public async Task InitializeAsync()
    {
        await Synchronizer.WaitAsync();

        try
        {
            await Database.InitializeAsync();
            await MessageBus.InitializeAsync();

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

            // The API checks the legal documents when it starts, so the tables must exist before that.
            await Database.Migrate();

            // Created before the host starts: ConfigureWebHost reads it when Services is first used.
            _virtualHost = await MessageBus.CreateVirtualHostAsync();

            using var scope = Services.CreateScope();

            var databaseContextInitializer = scope.ServiceProvider.GetRequiredService<DatabaseContextInitializer>();
            await databaseContextInitializer.Initialize();

            TestUser[] TestUsers =
            [
                new TestUser
                {
                    Email = "user1@gmail.com",
                    Password = "User123456!",
                    Role = RoleTypes.User
                },
                new TestUser
                {
                    Email = "user2@gmail.com",
                    Password = "User123456!",
                    Role = RoleTypes.User
                }
            ];

            var userInitializer = new TestUsersInitializer(scope);
            await userInitializer.InitializeUsers(TestUsers);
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
