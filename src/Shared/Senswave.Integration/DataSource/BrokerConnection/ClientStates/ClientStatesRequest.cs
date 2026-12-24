namespace Senswave.Integration.DataSource.BrokerConnection.ClientStates;

public record ClientStatesRequest
{
    public List<Guid> BrokerIds { get; set; } = [];
}
