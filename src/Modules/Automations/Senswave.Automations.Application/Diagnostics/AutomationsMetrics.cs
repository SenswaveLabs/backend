using Senswave.Automations.Domain.Runs;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using System.Diagnostics.Metrics;

namespace Senswave.Automations.Application.Diagnostics;

public sealed class AutomationsMetrics
{
    public const string EvaluationsName = "senswave.automations.evaluations";
    public const string EvaluationDurationName = "senswave.automations.evaluation.duration";
    public const string ResultsTriggeredName = "senswave.automations.results.triggered";
    public const string AutomationsName = "senswave.inventory.automations";

    /// <summary>The <c>automation.reason</c> of a run that threw an exception.</summary>
    public const string ExceptionReason = "Exception";

    private readonly Counter<long> _evaluations;
    private readonly Histogram<double> _evaluationDuration;
    private readonly Counter<long> _resultsTriggered;

    private long _enabledAutomations;
    private long _disabledAutomations;

    public AutomationsMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(SenswaveMeters.Automations);

        _evaluations = meter.CreateCounter<long>(
            EvaluationsName,
            unit: "{evaluation}",
            description: "Automations evaluated after their trigger fired, by outcome.");

        _evaluationDuration = meter.CreateHistogram(
            EvaluationDurationName,
            unit: "s",
            description: "Time to evaluate one automation after its trigger fired.",
            advice: new InstrumentAdvice<double> { HistogramBucketBoundaries = SenswaveMeters.DurationBuckets });

        _resultsTriggered = meter.CreateCounter<long>(
            ResultsTriggeredName,
            unit: "{result}",
            description: "Values sent to devices by executed automations.");

        meter.CreateObservableGauge(
            AutomationsName,
            () => new Measurement<long>[]
            {
                new(Interlocked.Read(ref _enabledAutomations), new KeyValuePair<string, object?>("automation.enabled", true)),
                new(Interlocked.Read(ref _disabledAutomations), new KeyValuePair<string, object?>("automation.enabled", false))
            },
            unit: "{automation}",
            description: "Number of automations.");
    }

    /// <summary>
    /// Records one run. Does nothing when the trigger did not fire; see
    /// <see cref="AutomationRunOutcomes.From"/>.
    /// </summary>
    public void RecordRun(Result run, TimeSpan duration)
    {
        if (AutomationRunOutcomes.From(run) is not { } outcome)
            return;

        var reason = run.IsSuccess ? Error.None.Code : SenswaveMeters.ErrorType(run);

        RecordEvaluation(outcome, reason, duration);
    }

    public void RecordException(TimeSpan duration) =>
        RecordEvaluation(AutomationRunOutcome.Failed, ExceptionReason, duration);

    public void RecordResultsTriggered(int count) => _resultsTriggered.Add(count);

    public void SetAutomations(long enabled, long disabled)
    {
        Interlocked.Exchange(ref _enabledAutomations, enabled);
        Interlocked.Exchange(ref _disabledAutomations, disabled);
    }

    private void RecordEvaluation(AutomationRunOutcome outcome, string reason, TimeSpan duration)
    {
        _evaluations.Add(1,
            new KeyValuePair<string, object?>("automation.outcome", OutcomeName(outcome)),
            new KeyValuePair<string, object?>("automation.reason", reason));

        _evaluationDuration.Record(duration.TotalSeconds);
    }

    private static string OutcomeName(AutomationRunOutcome outcome) => outcome switch
    {
        AutomationRunOutcome.Executed => "executed",
        AutomationRunOutcome.NotExecuted => "not_executed",
        AutomationRunOutcome.Skipped => "skipped",
        AutomationRunOutcome.Failed => "failed",
        _ => "unknown"
    };
}
