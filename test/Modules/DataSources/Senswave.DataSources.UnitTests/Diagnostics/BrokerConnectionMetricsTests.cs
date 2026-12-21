using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Diagnostics;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.TestInfrastructure.Metrics;

namespace Senswave.DataSources.UnitTests.Diagnostics;

[Trait("Collection", "UnitTests")]
public sealed class BrokerConnectionMetricsTests : IDisposable
{
    private readonly TestMeterFactory _meterFactory = new();
    private readonly Mock<IClientService> _clientServiceMock = new();
    private readonly BrokerConnectionMetrics _metrics;

    public BrokerConnectionMetricsTests()
    {
        _metrics = new BrokerConnectionMetrics(_meterFactory, _clientServiceMock.Object);
    }

    [Fact]
    public void GaugeReportsConnectedAndDisconnectedClients()
    {
        // Arrange
        _clientServiceMock.Setup(x => x.CountClients()).Returns((4, 1));
        using var clients = new MetricRecorder<int>(_meterFactory, BrokerConnectionMetrics.ClientsName);

        // Act
        var measurements = clients.Observe();

        // Assert
        Assert.Equal(4, measurements.Single(x => Equals(x.Tag("mqtt.client.connected"), true)).Value);
        Assert.Equal(1, measurements.Single(x => Equals(x.Tag("mqtt.client.connected"), false)).Value);
    }

    [Fact]
    public void FailedPublishIsCountedWithItsErrorCode()
    {
        // Arrange
        using var published = new MetricRecorder<long>(_meterFactory, BrokerConnectionMetrics.MessagesPublishedName);

        // Act
        _metrics.RecordMessagePublished(Result.Failure(Error.Failure("ClientNotConnected")));

        // Assert
        var measurement = Assert.Single(published.Measurements);
        Assert.Equal("failure", measurement.Tag("mqtt.message.result"));
        Assert.Equal("ClientNotConnected", measurement.Tag("error.type"));
    }

    public void Dispose() => _meterFactory.Dispose();
}
