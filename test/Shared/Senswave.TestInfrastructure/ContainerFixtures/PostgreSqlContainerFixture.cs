using System.Runtime.InteropServices;
using Testcontainers.PostgreSql;

namespace Senswave.TestInfrastructure.Fixtures;

public class PostgreSqlContainerFixture
{
    private const string UnixSocketAddr = "unix:/var/run/docker.sock";

    public PostgreSqlContainer Container { get; }

#pragma warning disable CA1822 // Mark members as static
    public string Image => "postgres:15";
    public string Database => "senswave";
    public string Username => "testuser";
    public string Password => "testuser";
#pragma warning restore CA1822 // Mark members as static

    public PostgreSqlContainerFixture()
    {
        var builder = new PostgreSqlBuilder()
                    .WithPortBinding(5432, true)
                    .WithImage(Image)
                    .WithDatabase(Database)
                    .WithUsername(Username)
                    .WithPassword(Password)
                    .WithCleanUp(true);

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            builder.WithDockerEndpoint(UnixSocketAddr);
        }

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
