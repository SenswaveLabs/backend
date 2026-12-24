using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.Brokers.Clients.Enums;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Collections.Concurrent;

namespace Senswave.EndTests.Homes.Homes;

/// <summary>
/// Answers the state of a broker only when the state of every expected broker was requested.
/// </summary>
public sealed class WaitingClientProxyEnvironment : BaseTestEnvironment
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    private readonly ConcurrentDictionary<Guid, bool> _requested = new();
    private readonly TaskCompletionSource _allRequested = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public IReadOnlyCollection<Guid> ExpectedBrokers { get; set; } = [];

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        var proxy = new Mock<IClientProxy>();
        proxy.Setup(x => x.ClientExists(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure([]));
        proxy.Setup(x => x.ClientState(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .Returns<Guid, CancellationToken>((brokerId, _) => WaitForAll(brokerId));

        builder.ConfigureTestServices(services => services.ReplaceService(proxy.Object));
    }

    private async Task<Result<ClientState>> WaitForAll(Guid brokerId)
    {
        _requested[brokerId] = true;

        if (ExpectedBrokers.All(_requested.ContainsKey))
            _allRequested.TrySetResult();

        try
        {
            await _allRequested.Task.WaitAsync(Timeout);
            return Result<ClientState>.Success(ClientState.Working);
        }
        catch (TimeoutException)
        {
            return Result<ClientState>.Failure([]);
        }
    }
}
