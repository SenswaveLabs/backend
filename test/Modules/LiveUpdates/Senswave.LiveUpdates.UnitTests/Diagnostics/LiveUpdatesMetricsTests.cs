using Senswave.LiveUpdates.Api.Diagnostics;
using Senswave.TestInfrastructure.Metrics;

namespace Senswave.LiveUpdates.UnitTests.Diagnostics;

[Trait("Collection", "UnitTests")]
public sealed class LiveUpdatesMetricsTests : IDisposable
{
    private readonly TestMeterFactory _meterFactory = new();
    private readonly LiveUpdatesMetrics _metrics;

    public LiveUpdatesMetricsTests()
    {
        _metrics = new LiveUpdatesMetrics(_meterFactory);
    }

    [Fact]
    public void SentUpdateHasNoCountAttribute()
    {
        // Arrange
        using var sent = new MetricRecorder<long>(_meterFactory, "senswave.live_updates.device.sent");

        // Act
        _metrics.RecordDeviceUpdateSent("DeviceTileAction", 12);

        // Assert
        var measurement = Assert.Single(sent.Measurements);
        Assert.Equal(["signalr.update.type"], measurement.Tags.Keys);
    }

    [Fact]
    public void RecipientCountGoesToHistogram()
    {
        // Arrange
        using var recipients = new MetricRecorder<int>(_meterFactory, "senswave.live_updates.recipients");

        // Act
        _metrics.RecordHomeUpdateSent("HomeUpdated", 3);

        // Assert
        var measurement = Assert.Single(recipients.Measurements);
        Assert.Equal(3, measurement.Value);
        Assert.Equal("home", measurement.Tag("signalr.channel"));
    }

    public void Dispose() => _meterFactory.Dispose();
}
