using Senswave.Integration.Shared;

namespace Senswave.Integration.Homes.DefaultBrokerId;

/*
 * Message send to Homes modules to get DefaultBrokerId
 */
public record DefaultBrokerResponse : BaseInternalResponse
{
    public Guid DefaultBrokerId { get; set; } = Guid.Empty;
}