namespace Senswave.DataSources.Api.Brokers.Brokers.Features.GetBrokers;

public record BrokerListItemDto
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string Server { get; init; }
    public string Description { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}
