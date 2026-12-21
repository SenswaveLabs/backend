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
    /// How often gauges that read the database, such as active users, refresh their values.
    /// </summary>
    public int StatisticsRefreshSeconds { get; set; } = 60;
}
