using Senswave.DataSources.Domain.Brokers.Clients.Enums;

namespace Senswave.DataSources.Application.Brokers.Clients.GetClientState;

public record ClientStateModel
{
    public ClientState State { get; set; } = ClientState.NotStarted;
    public Guid LatestSession { get; set; } = Guid.Empty;
}
