namespace Senswave.Infrastructure.Diagnostics.OpenTelemetry;

public class OpenTelemetryOptions
{
    public const string SectionName = "Diagnostics:OpenTelemetry";

    public bool Enabled { get; set; } = false;

    /// <summary>
    /// Part of traces that is kept, from 0 to 1. A trace continued from another service follows the
    /// decision of its parent, so a trace is kept or dropped as a whole.
    /// </summary>
    public double TraceSampleRatio { get; set; } = 0.01;

    /// <summary>
    /// Time between two reads of the database counts by the statistics worker.
    /// </summary>
    public int StatisticsRefreshSeconds { get; set; } = 300;

    public OpenTelemetryMetricsOptions Metrics { get; set; } = new();
}
