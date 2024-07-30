using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Infrastructure.Persistence;
using Senswave.TestInfrastructure.ContainerFixtures;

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
}
