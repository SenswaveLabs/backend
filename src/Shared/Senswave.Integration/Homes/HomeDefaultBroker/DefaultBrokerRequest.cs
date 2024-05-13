namespace Senswave.Integration.Homes.DefaultBrokerId;

public record DefaultBrokerRequest
{
    public Guid HomeId { get; set; }
    
    public Guid UserId { get; set; }
}