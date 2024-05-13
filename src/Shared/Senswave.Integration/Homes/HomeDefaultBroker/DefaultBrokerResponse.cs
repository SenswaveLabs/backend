using Senswave.Integration.Homes.GetHome;

namespace Senswave.Integration.Homes.DefaultBrokerId;

/*
 * Message send to Homes modules to get DefaultBrokerId
 */
public record DefaultBrokerResponse
{
    public Guid DefaultBrokerId { get; set; } = Guid.Empty;

    public DefaultBrokerStatusCode StatusCode{ get; set; }

    public bool IsFailure()
    {
        return StatusCode == DefaultBrokerStatusCode.Failure;
    }

}