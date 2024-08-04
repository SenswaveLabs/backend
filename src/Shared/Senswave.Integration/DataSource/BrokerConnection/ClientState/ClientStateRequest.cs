namespace Senswave.Integration.DataSource.BrokerConnection.ClientExists;

public record ClientStateRequest
{
    public Guid BrokerId { get; set; }
}
