using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.Diagnostics;
using Senswave.TestInfrastructure.Metrics;

namespace Senswave.Devices.UnitTests.Diagnostics;

[Trait("Collection", "UnitTests")]
public sealed class DevicesMetricsTests : IDisposable
{
    private readonly TestMeterFactory _meterFactory = new();
    private readonly DevicesMetrics _metrics;
    private readonly MetricRecorder<long> _actions;

    public DevicesMetricsTests()
    {
        _metrics = new DevicesMetrics(_meterFactory);
        _actions = new MetricRecorder<long>(_meterFactory, DevicesMetrics.ActionsName);
    }

    [Theory]
    [InlineData(DeviceActionSource.Tile, "tile")]
    [InlineData(DeviceActionSource.Widget, "widget")]
    [InlineData(DeviceActionSource.Automation, "automation")]
    public void SuccessfulActionIsCountedBySource(DeviceActionSource source, string expectedSource)
    {
        // Act
        _metrics.RecordAction(source, Result.Success());

        // Assert
        var measurement = Assert.Single(_actions.Measurements);
        Assert.Equal(expectedSource, measurement.Tag("action.source"));
        Assert.Equal("success", measurement.Tag("action.result"));
        Assert.Null(measurement.Tag("error.type"));
    }

    [Fact]
    public void FailedActionIsCountedWithItsErrorCode()
    {
        // Arrange
        var error = Error.Failure("DeviceNotPresent");

        // Act
        _metrics.RecordAction(DeviceActionSource.Widget, Result.Failure(error));

        // Assert
        var measurement = Assert.Single(_actions.Measurements);
        Assert.Equal("failure", measurement.Tag("action.result"));
        Assert.Equal("DeviceNotPresent", measurement.Tag("error.type"));
    }

    [Fact]
    public void DurationIsRecordedInSeconds()
    {
        // Arrange
        using var durations = new MetricRecorder<double>(_meterFactory, DevicesMetrics.ActionDurationName);

        // Act
        _metrics.RecordActionDuration(DeviceActionSource.Tile, TimeSpan.FromMilliseconds(250));

        // Assert
        var measurement = Assert.Single(durations.Measurements);
        Assert.Equal(0.25, measurement.Value, precision: 6);
        Assert.Equal("tile", measurement.Tag("action.source"));
    }

    [Fact]
    public void GaugeReportsTheLastDeviceCount()
    {
        // Arrange
        var inventory = new DevicesInventoryMetrics(_meterFactory);
        using var devices = new MetricRecorder<long>(_meterFactory, DevicesInventoryMetrics.DevicesName);
        inventory.SetDevices(7);

        // Act
        var measurement = Assert.Single(devices.Observe());

        // Assert
        Assert.Equal(7, measurement.Value);
    }

    public void Dispose()
    {
        _actions.Dispose();
        _meterFactory.Dispose();
    }
}
