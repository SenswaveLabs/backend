using Senswave.DataSources.Domain.Brokers.Enums;

namespace Senswave.DataSources.Application.Brokers.Features.GetClientState;

public record GetClientStateModel
{
    public ClientState State { get; set; } = ClientState.NotStarted;
    public Guid LatestSession { get; set; } = Guid.Empty;
}
