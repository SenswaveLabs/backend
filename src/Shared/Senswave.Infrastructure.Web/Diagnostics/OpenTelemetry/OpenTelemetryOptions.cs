namespace Senswave.Infrastructure.Web.Diagnostics.OpenTelemetry;

public class OpenTelemetryOptions
{
    public const string SectionName = "Diagnostics:OpenTelemetry";

    public bool Enabled { get; set; } = false;

    public string ServiceName { get; set; } = string.Empty;

    public string ExporterUrl { get; set; } = string.Empty;
}
