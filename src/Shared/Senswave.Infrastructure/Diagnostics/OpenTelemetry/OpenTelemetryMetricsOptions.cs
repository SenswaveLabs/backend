namespace Senswave.Infrastructure.Diagnostics.OpenTelemetry;

/// <summary>
/// One switch for each exported meter, read once at startup: a change needs a restart. Every
/// series costs money in Grafana Cloud, so a meter with many series can be turned off.
/// </summary>
public class OpenTelemetryMetricsOptions
{
    public bool Runtime { get; set; } = true;

    public bool Process { get; set; } = true;

    public bool AspNetCore { get; set; } = true;

    public bool HttpClient { get; set; } = true;

    public bool SqlClient { get; set; } = true;

    public bool Npgsql { get; set; } = true;

    public bool Smtp { get; set; } = true;

    /// <summary>
    /// Off by default: counters and duration histograms for every consumer and message type make
    /// thousands of series.
    /// </summary>
    public bool MassTransit { get; set; } = false;

    public bool Users { get; set; } = true;

    public bool Devices { get; set; } = true;

    public bool Homes { get; set; } = true;

    public bool Automations { get; set; } = true;

    public bool DataSources { get; set; } = true;

    public bool BrokerConnection { get; set; } = true;

    public bool LiveUpdates { get; set; } = true;

    public IEnumerable<string> SenswaveMeterNames()
    {
        if (Users) yield return SenswaveMeters.Users;
        if (Devices) yield return SenswaveMeters.Devices;
        if (Homes) yield return SenswaveMeters.Homes;
        if (Automations) yield return SenswaveMeters.Automations;
        if (DataSources) yield return SenswaveMeters.DataSources;
        if (BrokerConnection) yield return SenswaveMeters.BrokerConnection;
        if (LiveUpdates) yield return SenswaveMeters.LiveUpdates;
    }
}
