namespace Senswave.Integration.Homes.DefaultBroker;

public record DefaultBrokerRequest
{
    public Guid HomeId { get; set; }
    
    public Guid UserId { get; set; }
}