using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace Senswave.TestInfrastructure.ContainerFixtures;

public class HiveMqContainerFixture
{
    public IContainer Container { get; }

    public static string Image => "hivemq/hivemq-ce:latest";

    public HiveMqContainerFixture()
    {
        var builder = new ContainerBuilder()
            .WithImage(Image)
            .WithPortBinding(1883, true);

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
