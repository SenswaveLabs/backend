using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Senswave.Devices.Domain.Operations.Options;
using Senswave.Infrastructure.Persistence;
using Senswave.TestInfrastructure.Fixtures.Database;
using Senswave.TestInfrastructure.Fixtures.MessageBus;

namespace Senswave.TestInfrastructure.Extensions;

public static class TestEnvironmentExtensions
{
    public static void ReplaceDatabaseName(this IServiceCollection services)
    {
        services.Configure<PostgreSqlOptions>(options =>
        {
            options.Database = $"{DateTime.UtcNow:dd-MM-yyyy-HH-mm-ss}";
        });
    }

    public static void ReplaceRabbitMqBus(this IServiceCollection services, IMessageBus messageBus)
    {
        services.AddMassTransitTestHarness(bus =>
        {
            bus.SetKebabCaseEndpointNameFormatter();

            bus.UsingRabbitMq((context, config) =>
            {
                config.Host(new Uri(messageBus.GetConnectionString()), host =>
                {
                    host.Username(messageBus.GetUsername());
                    host.Password(messageBus.GetPassword());
                });
                config.ConfigureEndpoints(context);
            });
        });
    }
    public static void ReplacePostgreSql(this IServiceCollection services, IDatabase database)
    {
        services.Configure<PostgreSqlOptions>(options =>
        {
            options.Port = database.GetPort().ToString();
            options.Host = database.GetHostname();
            options.Username = database.GetUsername();
            options.Password = database.GetPassword();
            options.Database = database.GetDatabase();
        });
    }

    public static void ReplaceOperationOptions(this IServiceCollection services, OperationOptions options)
    {
        var serviceDescriptor = services.FirstOrDefault(descriptor => descriptor.GetType() == typeof(IOptions<OperationOptions>));
        
        if (serviceDescriptor != null)
            services.Remove(serviceDescriptor);

        services.AddSingleton(Options.Create(options));
    }
}
