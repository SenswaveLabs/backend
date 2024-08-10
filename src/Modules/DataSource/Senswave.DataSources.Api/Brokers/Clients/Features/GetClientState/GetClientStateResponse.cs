namespace Senswave.DataSources.Api.Brokers.Clients.Features.GetClientState;

public class GetClientStateResponse
{
    public string ConnectionStatus { get; set; }
    public Guid LatestSessionId { get; set; }
}
