namespace Senswave.DataSources.EndTests.Models;

public class BrokerListDto
{
    [JsonPropertyName("items")]
    public IEnumerable<BrokerDto> Items { get; set; } = [];
}
