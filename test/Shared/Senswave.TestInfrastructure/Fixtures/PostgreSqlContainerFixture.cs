using System.Runtime.InteropServices;
using Testcontainers.PostgreSql;

namespace Senswave.TestInfrastructure.ContainerFixtures;

public class PostgreSqlContainerFixture
{
    private const string UnixSocketAddr = "unix:/var/run/docker.sock";

    public PostgreSqlContainer Container { get; }

    public static string Image => "postgres:16.3";
    public static string Database => "senswave";
    public static string Username => "testuser";
    public static string Password => "testuser";

    public string Hostname => Container.Hostname;

    public PostgreSqlContainerFixture()
    {
        var builder = new PostgreSqlBuilder()
                    .WithPortBinding(5432, true)
                    .WithImage(Image)
                    .WithDatabase(Database)
                    .WithUsername(Username)
                    .WithPassword(Password)
                    .WithCleanUp(true);

        if (Environment.GetEnvironmentVariable("TESTCONTAINERS_REUSE_ENABLE")=="true")
            builder.WithReuse(true);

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
