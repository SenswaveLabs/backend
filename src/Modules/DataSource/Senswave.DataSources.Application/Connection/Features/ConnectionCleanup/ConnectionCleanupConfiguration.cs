namespace Senswave.DataSources.Application.Connection.Features.ConnectionClearing;

public class ConnectionCleanupConfiguration
{
    public const string SectionName = "Connection:Cleanup";

    public int BatchSize {  get; set; }
    public bool Enabled { get; set; }
    public double CleanupSpanMinutes { get; set; }
    public double ConnectionSpanMinutes { get; set; }
}
