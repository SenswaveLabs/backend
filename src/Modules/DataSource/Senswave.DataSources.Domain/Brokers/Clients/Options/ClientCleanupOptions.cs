using Senswave.DataSources.Domain.Brokers.Brokers.Options;

namespace Senswave.DataSources.Domain.Brokers.Clients.Options;

public class ClientCleanupOptions
{
    public const string SectionName = $"{BrokerOptions.SectionName}:Cleanup";

    public bool Enabled { get; set; } = true;
    public double CleanupSpanMinutes { get; set; } = 60;
    public int ClientCleanupSpanMiliseconds { get; set; } = 120000;
}
