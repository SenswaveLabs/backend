using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Senswave.Infrastructure.Persistence;
using Senswave.Api;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestSetup.Initializers;
using Senswave.TestInfrastructure.Fixtures.Database;
using Senswave.TestInfrastructure.Fixtures.MessageBus;

namespace Senswave.TestInfrastructure.TestEnvironments.Base;

public class BaseTestEnvironment : WebApplicationFactory<Program>, IAsyncLifetime
{

#if DEBUG
    internal static readonly IDatabase Database = new PostgreSqlFixture();
    internal static readonly IMessageBus MessageBus = new RabbitMqFixture();
#else
    internal static readonly IDatabase Database = new PostgreSqlContainerFixture();
    internal static readonly IMessageBus MessageBus = new RabbitMqContainerFixture();
#endif

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            //services.ReplaceDatabaseName();
            services.ReplaceRabbitMqBus(MessageBus);
            services.ReplacePostgreSql(Database);
        });
    }

    public async Task InitializeAsync()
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
