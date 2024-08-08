using Senswave.TestInfrastructure.ContainerFixtures;
using Testcontainers.RabbitMq;

namespace Senswave.TestInfrastructure.Fixtures.Mqtt;

public class RabbitMqMqttContainerFixture : RabbitMqContainerFixture, IAsyncLifetime, IMqttFixture
{
    public string Hostname => "localhost";
    public int Port => 1883;
    public bool UseTls => false;
    public string MqttVersion => "MqttV310";

    public string MqttPassword => Password;
    public string MqttUsername => Username;

    public RabbitMqMqttContainerFixture()
    {
        var builder = new RabbitMqBuilder()
            .WithImage("rabbitmq:latest")
            .WithPortBinding(15672, true)
            .WithPortBinding(5672, true)
            .WithPortBinding(1883, true)
            .WithPassword(Password)
            .WithUsername(Username);

#if DEBUG
        builder.WithReuse(true);
#endif

        Container = builder.Build();
    }


    public async new Task InitializeAsync()
    {
        await Container.StartAsync();
        await Container.ExecAsync(["rabbitmq-plugins", "enable", "rabbitmq_mqtt"]);
        await Container.StopAsync();
        await Container.StartAsync();
    }
}
