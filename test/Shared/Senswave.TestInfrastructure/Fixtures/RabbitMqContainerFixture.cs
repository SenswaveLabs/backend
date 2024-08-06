using Testcontainers.RabbitMq;

namespace Senswave.TestInfrastructure.ContainerFixtures;

public class RabbitMqContainerFixture
{
    public RabbitMqContainer Container { get; }

    public static string Username => "testguest";
    public static string Password => "testguest";

    public RabbitMqContainerFixture()
    {
        var builder = new RabbitMqBuilder()
            .WithImage("rabbitmq:latest")
            .WithPortBinding(15672, true)
            .WithPortBinding(5672, true)
            .WithPortBinding(1883, true)
            .WithPassword(Password)
            .WithUsername(Username);

        if (Environment.GetEnvironmentVariable("TESTCONTAINERS_REUSE_ENABLE")=="true")
            builder.WithReuse(true);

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
