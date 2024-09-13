using DotNet.Testcontainers.Containers;
using System.Runtime.InteropServices;
using Testcontainers.PostgreSql;

namespace Senswave.TestInfrastructure.Fixtures.Database;

public class PostgreSqlContainerFixture : IDatabase
{
    private const string UnixSocketAddr = "unix:/var/run/docker.sock";

    public PostgreSqlContainer Container { get; }

    private static string Image => "postgres:16.3";
    private static string Database => "senswave";
    private static string Username => "testuser";
    private static string Password => "testuser";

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

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            builder.WithDockerEndpoint(UnixSocketAddr);

        Container = builder.Build();
    }

    public int GetPort() => Container.GetMappedPublicPort(5432);
    public string GetHostname() => Container.Hostname;
    public string GetUsername() => Username;
    public string GetPassword() => Password;
    public string GetDatabase() => Database;
    public bool IsWorking() => Container.State == TestcontainersStates.Running;

    public async Task InitializeAsync()
    {
        await Container.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await Container.StopAsync();
    }
}
