using Senswave.Abstractions.Resulting;
using Senswave.Automations.Application.Diagnostics;
using Senswave.Automations.Domain.Runs;
using Senswave.TestInfrastructure.Metrics;
using Xunit;

namespace Senswave.Automations.UnitTests.Diagnostics;

[Trait("Collection", "UnitTests")]
public sealed class AutomationsMetricsTests : IDisposable
{
    private readonly TestMeterFactory _meterFactory = new();
    private readonly AutomationsMetrics _metrics;
    private readonly MetricRecorder<long> _evaluations;

    public AutomationsMetricsTests()
    {
        _metrics = new AutomationsMetrics(_meterFactory);
        _evaluations = new MetricRecorder<long>(_meterFactory, AutomationsMetrics.EvaluationsName);
    }

    [Fact]
    public void ExecutedRunIsCountedWithoutReason()
    {
        // Act
        _metrics.RecordRun(Result.Success(), TimeSpan.FromMilliseconds(5));

        // Assert
        var measurement = Assert.Single(_evaluations.Measurements);
        Assert.Equal("executed", measurement.Tag("automation.outcome"));
        Assert.Equal(Error.None.Code, measurement.Tag("automation.reason"));
    }

    [Fact]
    public void BlockedRunIsCountedWithItsReason()
    {
        // Act
        _metrics.RecordRun(Result.Failure(AutomationRunErrors.Cooldown), TimeSpan.Zero);

        // Assert
        var measurement = Assert.Single(_evaluations.Measurements);
        Assert.Equal("skipped", measurement.Tag("automation.outcome"));
        Assert.Equal(AutomationRunErrors.Cooldown.Code, measurement.Tag("automation.reason"));
    }

    [Fact]
    public void RunWhoseTriggerDidNotFireIsNotCounted()
    {
        // Act
        _metrics.RecordRun(Result.Failure(AutomationRunErrors.ValueNotChanged), TimeSpan.Zero);

        // Assert
        Assert.Empty(_evaluations.Measurements);
    }

    [Fact]
    public void ExceptionIsCountedAsFailed()
    {
        // Act
        _metrics.RecordException(TimeSpan.Zero);

        // Assert
        var measurement = Assert.Single(_evaluations.Measurements);
        Assert.Equal("failed", measurement.Tag("automation.outcome"));
        Assert.Equal(AutomationsMetrics.ExceptionReason, measurement.Tag("automation.reason"));
    }

    [Fact]
    public void GaugeReportsEnabledAndDisabledAutomations()
    {
        // Arrange
        var inventory = new AutomationsInventoryMetrics(_meterFactory);
        using var automations = new MetricRecorder<long>(_meterFactory, AutomationsInventoryMetrics.AutomationsName);
        inventory.SetAutomations(enabled: 3, disabled: 2);

        // Act
        var measurements = automations.Observe();

        // Assert
        Assert.Equal(3, measurements.Single(x => Equals(x.Tag("automation.enabled"), true)).Value);
        Assert.Equal(2, measurements.Single(x => Equals(x.Tag("automation.enabled"), false)).Value);
    }

    public void Dispose()
    {
        _evaluations.Dispose();
        _meterFactory.Dispose();
    }
}
