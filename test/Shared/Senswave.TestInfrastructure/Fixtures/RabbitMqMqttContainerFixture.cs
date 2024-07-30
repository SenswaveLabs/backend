namespace Senswave.TestInfrastructure.ContainerFixtures;

public class RabbitMqMqttContainerFixture : RabbitMqContainerFixture, IAsyncLifetime
{
    public async new Task InitializeAsync()
    {
        await Container.StartAsync();
        await Container.ExecAsync(["rabbitmq-plugins", "enable", "rabbitmq_mqtt"]);
        await Container.StopAsync();
        await Container.StartAsync();
    }
}
