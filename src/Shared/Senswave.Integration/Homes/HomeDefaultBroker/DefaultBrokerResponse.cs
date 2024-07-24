using Senswave.Integration.Shared;

namespace Senswave.Integration.Homes.HomeDefaultBroker;

/*
 * Message send to Homes modules to get DefaultBrokerId
 */
public record DefaultBrokerResponse : BaseInternalResponse
{
    public Guid DefaultBrokerId { get; set; } = Guid.Empty;
}