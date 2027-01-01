using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Moq;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.DataSources;

public sealed class MockedClientProxyEnvironment : BaseTestEnvironment
{
    public Mock<IClientProxy> Proxy { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.ConfigureTestServices(services => services.ReplaceService(Proxy.Object));
    }
}
