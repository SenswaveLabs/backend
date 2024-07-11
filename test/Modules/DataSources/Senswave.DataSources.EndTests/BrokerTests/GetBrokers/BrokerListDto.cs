namespace Senswave.DataSources.EndTests.BrokerTests.GetBrokers;

public class BrokerListDto
{
    [JsonPropertyName("items")]
    public IEnumerable<BrokerDto> Items { get; set; } = [];
}
