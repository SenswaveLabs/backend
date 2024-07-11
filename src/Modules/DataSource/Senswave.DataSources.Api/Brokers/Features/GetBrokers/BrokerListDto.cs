namespace Senswave.DataSources.Api.Brokers.Features.GetBrokers;

public class BrokerListDto
{
    public IEnumerable<BrokerListItemDto> Items { get; set; } = [];
}
