using Testcontainers.RabbitMq;

namespace Senswave.TestInfrastructure.ContainerFixtures;

public class RabbitMqContainerFixture : IAsyncLifetime
{
    public RabbitMqContainer Container;

    public static string Username => "testguest";
    public static string Password => "testguest";

    public RabbitMqContainerFixture()
    {
        var builder = new RabbitMqBuilder()
            .WithImage("rabbitmq:latest")
            .WithPortBinding(15672, true)
            .WithPortBinding(5672, true)
            .WithPassword(Password)
            .WithUsername(Username);

#if DEBUG
        builder.WithReuse(true);
#endif

        Container = builder.Build();
    }

    public async Task InitializeAsync()
    {
        await Container.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await Container.StopAsync();
    }
}
