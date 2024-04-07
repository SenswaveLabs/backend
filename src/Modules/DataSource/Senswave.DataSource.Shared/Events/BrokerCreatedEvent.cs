namespace Senswave.DataSources.Shared.Events;

public record BrokerCreatedEvent
{
    public Guid Id { get; init; }

    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;

    public string Url { get; init; } = string.Empty;
    public string ClientName { get; init; } = string.Empty;
    public string Protocol { get; init; } = string.Empty;
    public short Port { get; init; }

    public DateTime CreatedAtUtc { get; init; }
}
