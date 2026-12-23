using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using System.Diagnostics.Metrics;

namespace Senswave.Devices.Application.Diagnostics;

public sealed class DevicesMetrics
{
    public const string ActionsName = "senswave.devices.actions";
    public const string ActionDurationName = "senswave.devices.action.duration";

    private readonly Counter<long> _actions;
    private readonly Histogram<double> _actionDuration;

    public DevicesMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(SenswaveMeters.Devices);

        _actions = meter.CreateCounter<long>(
            ActionsName,
            unit: "{action}",
            description: "Values sent to devices by users and automations.");

        _actionDuration = meter.CreateHistogram(
            ActionDurationName,
            unit: "s",
            description: "Time to send a value to a device.",
            advice: new InstrumentAdvice<double> { HistogramBucketBoundaries = SenswaveMeters.DurationBuckets });
    }

    public void RecordAction(DeviceActionSource source, Result result)
    {
        if (result.IsSuccess)
        {
            _actions.Add(1,
                new KeyValuePair<string, object?>("action.source", SourceName(source)),
                new KeyValuePair<string, object?>("action.result", "success"));
            return;
        }

        _actions.Add(1,
            new KeyValuePair<string, object?>("action.source", SourceName(source)),
            new KeyValuePair<string, object?>("action.result", "failure"),
            new KeyValuePair<string, object?>("error.type", SenswaveMeters.ErrorType(result)));
    }

    public void RecordActionDuration(DeviceActionSource source, TimeSpan duration) =>
        _actionDuration.Record(duration.TotalSeconds,
            new KeyValuePair<string, object?>("action.source", SourceName(source)));

    private static string SourceName(DeviceActionSource source) => source switch
    {
        DeviceActionSource.Tile => "tile",
        DeviceActionSource.Widget => "widget",
        DeviceActionSource.Automation => "automation",
        _ => "unknown"
    };
}
