namespace Senswave.Integration.Homes.HomeDefaultBroker;

public record DefaultBrokerRequest
{
    public Guid HomeId { get; set; }

    public Guid UserId { get; set; }
}