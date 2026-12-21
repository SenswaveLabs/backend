using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Features.Cleanup;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.DataSources.Domain.Brokers.Clients.Entities;
using Senswave.DataSources.Domain.Brokers.Clients.Options;

namespace Senswave.DataSources.UnitTests.Clients.ClientCleanup;

[Trait("Collection", "UnitTests")]
public class CleanupServiceTests
{
    private static readonly TimeSpan CleanupSpan = TimeSpan.FromSeconds(120);

    private readonly FakeTimeProvider _time = new();
    private readonly Mock<IClientService> _clientServiceMock = new();
    private readonly Mock<IClient> _clientMock = new();
    private readonly Guid _clientId = Guid.NewGuid();
    private readonly CleanupService _service;

    public CleanupServiceTests()
    {
        _clientMock.Setup(x => x.Remove).Returns(true);
        _clientMock.Setup(x => x.DisconnectedAtUtc).Returns(_time.GetUtcNow().UtcDateTime);

        _clientServiceMock.Setup(x => x.GetClientIds()).Returns(Result<List<Guid>>.Success([_clientId]));
        _clientServiceMock.Setup(x => x.GetClient(_clientId)).Returns(Result<IClient>.Success(_clientMock.Object));
        _clientServiceMock
            .Setup(x => x.StopClient(_clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Guid>.Success(_clientId));

        _service = new CleanupService(
            _clientServiceMock.Object,
            Options.Create(new ClientCleanupOptions { ClientCleanupSpanMiliseconds = (int)CleanupSpan.TotalMilliseconds }),
            _time,
            NullLogger<CleanupService>.Instance);
    }

    [Fact]
    public void KeepsClientUntilTheCleanupSpanHasPassed()
    {
        // Arrange
        _time.Advance(CleanupSpan);

        // Act
        _service.RemoveUnusedClients(CancellationToken.None);

        // Assert
        _clientServiceMock.Verify(x => x.StopClient(_clientId, It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public void StopsClientAfterTheCleanupSpan()
    {
        // Arrange
        _time.Advance(CleanupSpan + TimeSpan.FromTicks(1));

        // Act
        _service.RemoveUnusedClients(CancellationToken.None);

        // Assert
        _clientServiceMock.Verify(x => x.StopClient(_clientId, It.IsAny<CancellationToken>()), Times.Once);
    }
}
