using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Senswave.Infrastructure.Messaging.Options;
using Senswave.Infrastructure.Messaging.Tracking;
using Senswave.Infrastructure.Persistence;
using Senswave.Presentation.Migrator;
using Senswave.TestInfrastructure.Fixtures.Database;
using Senswave.TestInfrastructure.Fixtures.MessageBus;
using Senswave.Users.Application.Auth.Google.Services;
using System.Globalization;

namespace Senswave.TestInfrastructure.Extensions;

public static partial class TestEnvironmentExtensions
{
    public static void ReplaceBusToInMemory(this IServiceCollection services)
    {
        services.ReplaceOptions(new MessageBusOptions { Type = "InMemory" });
    }

    public static void ReplaceRabbitMqBus(this IServiceCollection services, IMessageBus messageBus, string virtualHost)
    {
        var hostUri = new UriBuilder(messageBus.GetConnectionString()) { Path = "/" + virtualHost }.Uri;

        services.AddMassTransitTestHarness(bus =>
        {
            bus.SetKebabCaseEndpointNameFormatter();

            bus.UsingRabbitMq((context, config) =>
            {
                config.Host(hostUri, host =>
                {
                    host.Username(messageBus.GetUsername());
                    host.Password(messageBus.GetPassword());
                });
                config.UseRequestTracking(context);
                config.ConfigureEndpoints(context);
            });
        });
    }

    public static void ReplaceGoogleServices(this IServiceCollection services, IGoogleService service)
    {
        services.ReplaceService(service);
    }

    public static void ReplacePostgreSql(this IServiceCollection services, IDatabase database)
    {
        services.Configure<PostgreSqlOptions>(options => options.Use(database));
    }

    public static Task Migrate(this IDatabase database)
    {
        var options = new PostgreSqlOptions();
        options.Use(database);

        return new DatabaseMigrator(options, NullLogger<DatabaseMigrator>.Instance).Migrate();
    }

    private static void Use(this PostgreSqlOptions options, IDatabase database)
    {
        options.Port = database.GetPort().ToString(CultureInfo.InvariantCulture);
        options.Host = database.GetHostname();
        options.Username = database.GetUsername();
        options.Password = database.GetPassword();
        options.Database = database.GetDatabase();
    }

    public static void ReplaceOptions<T>(this IServiceCollection services, T options) where T : class, new()
    {
        var serviceDescriptor = services.FirstOrDefault(descriptor => descriptor.GetType() == typeof(IOptions<T>));
        var snapshotServiceDescriptor = services.FirstOrDefault(descriptor => descriptor.GetType() == typeof(IOptionsSnapshot<T>));

        if (serviceDescriptor != null)
            services.Remove(serviceDescriptor);

        if (snapshotServiceDescriptor != null)
            services.Remove(snapshotServiceDescriptor);

        services.AddSingleton(Options.Create(options));
        services.AddSingleton<IOptionsSnapshot<T>>(sp => new StaticOptionsSnapshot<T>(options));
    }

    public static void ReplaceService<T>(this IServiceCollection services, T service) where T : class
    {
        var serviceDescriptor = services.FirstOrDefault(descriptor => descriptor.GetType() == typeof(T));

        if (serviceDescriptor != null)
            services.Remove(serviceDescriptor);

        services.AddSingleton(service);
    }
}
