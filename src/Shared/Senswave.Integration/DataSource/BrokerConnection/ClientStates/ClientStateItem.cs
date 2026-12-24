namespace Senswave.Integration.DataSource.BrokerConnection.ClientStates;

public record ClientStateItem
{
    public Guid BrokerId { get; set; }
    public int ClientState { get; set; }
}
