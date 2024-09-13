using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Senswave.Devices.Domain.Operations.Options;
using Senswave.Infrastructure.Persistence;
using Senswave.TestInfrastructure.Fixtures.Postgres;
using Senswave.TestInfrastructure.Fixtures.RabbitMq;

namespace Senswave.TestInfrastructure.Extensions;

public static class TestEnvironmentExtensions
{
    public static void ReplaceRabbitMqBus(this IServiceCollection services, RabbitMqContainerFixture fixture)
    {
        var connectionString = fixture.Container.GetConnectionString();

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
    public static void ReplacePostgreSql(this IServiceCollection services, PostgreSqlContainerFixture fixture)
    {
        services.Configure<PostgreSqlOptions>(options =>
        {
            options.Port = fixture.Container.GetMappedPublicPort(5432).ToString();
            options.Host = fixture.Hostname;
            options.Username = PostgreSqlContainerFixture.Username;
            options.Password = PostgreSqlContainerFixture.Password;
            options.Database = PostgreSqlContainerFixture.Database;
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
