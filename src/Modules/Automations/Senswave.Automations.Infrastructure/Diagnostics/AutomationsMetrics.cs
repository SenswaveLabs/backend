using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using System.Diagnostics.Metrics;

namespace Senswave.Automations.Infrastructure.Diagnostics;

public sealed class AutomationsMetrics
{
    public const string EvaluationsName = "senswave.automations.evaluations";
    public const string EvaluationDurationName = "senswave.automations.evaluation.duration";
    public const string ResultsTriggeredName = "senswave.automations.results.triggered";

    public const string ExceptionReason = "Exception";

    private readonly Counter<long> _evaluations;
    private readonly Histogram<double> _evaluationDuration;
    private readonly Counter<long> _resultsTriggered;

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
    }

    /// <summary>
    /// Counts one run. A run whose trigger did not fire is not counted: the automation is gone, has
    /// no trigger on the operation or the value did not change.
    /// </summary>
    public void RecordRun(Result run, TimeSpan duration)
    {
        if (run.IsSuccess)
        {
            RecordEvaluation("executed", Error.None.Code, duration);
            return;
        }

        var reason = SenswaveMeters.ErrorType(run);

        if (FailureOutcome(reason) is { } outcome)
            RecordEvaluation(outcome, reason, duration);
    }

    public void RecordException(TimeSpan duration) => RecordEvaluation("failed", ExceptionReason, duration);

    public void RecordResultsTriggered(int count) => _resultsTriggered.Add(count);

    private void RecordEvaluation(string outcome, string reason, TimeSpan duration)
    {
        _evaluations.Add(1,
            new KeyValuePair<string, object?>("automation.outcome", outcome),
            new KeyValuePair<string, object?>("automation.reason", reason));

        _evaluationDuration.Record(duration.TotalSeconds);
    }

    private static string? FailureOutcome(string errorCode) => errorCode switch
    {
        "AutomationNotFound" or "NoTrigger" or "ValueNotChanged" => null,
        "ConditionsNotMet" => "not_executed",
        "AutomationDisabled" or "Cooldown" or "AutomationDailyLimit" or "HomeDailyLimit" => "skipped",
        _ => "failed"
    };
}
