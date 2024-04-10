namespace Senswave.DataSources.Shared.Events;

public record BrokerConnectionDeletedEvent
{
    public Guid Id { get; init; }
}