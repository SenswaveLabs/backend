namespace Senswave.TestInfrastructure.Fixtures.MessageBus;

public interface IMessageBus : IAsyncLifetime
{
    string GetConnectionString();
    string GetUsername();
    string GetPassword();
    bool IsWorking();

    /// <summary>Creates a virtual host that only one test host uses, and returns its name.</summary>
    Task<string> CreateVirtualHostAsync();

    Task DeleteVirtualHostAsync(string virtualHost);
}
