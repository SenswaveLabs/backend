using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.Brokers.Clients.Enums;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.Homes.Homes;

public sealed class WorkingClientProxyEnvironment : BaseTestEnvironment
{
    public Mock<IClientProxy> Proxy { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        Proxy.Setup(x => x.ClientExists(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure([]));
        Proxy.Setup(x => x.ClientStates(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyCollection<Guid> brokerIds, CancellationToken _) =>
                Result<IReadOnlyDictionary<Guid, ClientState>>.Success(brokerIds.ToDictionary(x => x, _ => ClientState.Working)));

        builder.ConfigureTestServices(services => services.ReplaceService(Proxy.Object));
    }
}
