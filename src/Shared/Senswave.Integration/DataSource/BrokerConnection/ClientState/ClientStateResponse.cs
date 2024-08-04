using Senswave.Integration.Shared;

namespace Senswave.Integration.DataSource.BrokerConnection.ClientExists;

public record ClientStateResponse : BaseInternalResponse
{
    public int ClientState { get; set; } = 0;
}
