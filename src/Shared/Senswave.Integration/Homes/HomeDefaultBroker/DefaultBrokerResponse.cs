using Senswave.Integration.Shared;

namespace Senswave.Integration.Homes.HomeDefaultBroker;

/*
 * Message send to Homes modules to get DataSourceId
 */
public record DefaultBrokerResponse : BaseInternalResponse
{
    public Guid DataSourceId { get; set; } = Guid.Empty;
}