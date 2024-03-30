namespace Senswave.DataSources.Application.Contracts;

public record BrokerConnectionListItemDto
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string Description { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}
