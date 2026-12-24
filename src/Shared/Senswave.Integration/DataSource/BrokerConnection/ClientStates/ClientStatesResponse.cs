using Senswave.Integration.Shared;

namespace Senswave.Integration.DataSource.BrokerConnection.ClientStates;

public record ClientStatesResponse : BaseInternalResponse
{
    public List<ClientStateItem> Clients { get; set; } = [];
}
