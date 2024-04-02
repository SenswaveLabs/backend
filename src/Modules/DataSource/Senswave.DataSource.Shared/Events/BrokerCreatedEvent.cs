namespace Senswave.DataSources.Shared.Events;

public record BrokerConnectionCreatedEvent
{
    public Guid Id { get; init; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public short Port { get; set; }
    public string Protocol { get; set; } = string.Empty;
}
