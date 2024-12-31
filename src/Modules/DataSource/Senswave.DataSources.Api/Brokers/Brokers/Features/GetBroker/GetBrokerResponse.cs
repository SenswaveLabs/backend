namespace Senswave.DataSources.Api.Brokers.Brokers.Features.GetBroker;

public class GetBrokerResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string Description { get; init; }

    public string Url { get; init; }
    public string ProtocolVersion { get; init; }
    public string ClientName { get; init; }
    public int Port { get; init; }

    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}
