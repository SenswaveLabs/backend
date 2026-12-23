using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Runs;
using Senswave.Automations.Infrastructure.Diagnostics;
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

    public static TheoryData<Error, string> CountedErrors => new()
    {
        { AutomationRunErrors.ConditionsNotMet, "not_executed" },
        { AutomationRunErrors.Disabled, "skipped" },
        { AutomationRunErrors.Cooldown, "skipped" },
        { AutomationRunErrors.AutomationDailyLimit, "skipped" },
        { AutomationRunErrors.HomeDailyLimit, "skipped" },
        { AutomationRunErrors.ConditionValueMissing, "failed" },
        { AutomationRunErrors.InvalidCondition, "failed" },
        { AutomationRunErrors.InvalidTrigger, "failed" },
        { Error.Unknown, "failed" }
    };

    [Theory]
    [MemberData(nameof(CountedErrors))]
    public void FailedRunIsCountedWithItsReason(Error error, string outcome)
    {
        // Act
        _metrics.RecordRun(Result.Failure(error), TimeSpan.Zero);

        // Assert
        var measurement = Assert.Single(_evaluations.Measurements);
        Assert.Equal(outcome, measurement.Tag("automation.outcome"));
        Assert.Equal(error.Code, measurement.Tag("automation.reason"));
    }

    public static TheoryData<Error> TriggerErrors =>
    [
        AutomationRunErrors.AutomationNotFound,
        AutomationRunErrors.NoTrigger,
        AutomationRunErrors.ValueNotChanged
    ];

    [Theory]
    [MemberData(nameof(TriggerErrors))]
    public void RunWhoseTriggerDidNotFireIsNotCounted(Error error)
    {
        // Act
        _metrics.RecordRun(Result.Failure(error), TimeSpan.Zero);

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

    public void Dispose()
    {
        _evaluations.Dispose();
        _meterFactory.Dispose();
    }
}
