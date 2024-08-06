namespace Senswave.DataSources.EndTests.Brokers.Brokers.GetBrokers;

public class BrokerListDto
{
    [JsonPropertyName("items")]
    public IEnumerable<BrokerDto> Items { get; set; } = [];
}
