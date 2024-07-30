namespace Senswave.DataSources.Domain.Brokers.Options;

public class BrokerOptions
{
    public const string SectionName = "Modules:DataSource:Brokers";

    public bool IsCluster { get; set; } = false;
}
