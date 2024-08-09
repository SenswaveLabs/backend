
namespace Senswave.DataSources.Api.Brokers.Features.GetClientState;

public class GetClientStateResponse
{
    public string ConnectionStatus { get; set; }
    public Guid LatestSessionId { get; set; }
}
