using Senswave.Integration.Shared;

namespace Senswave.Integration.Homes.Home;

public record HomeResponse : BaseInternalResponse
{
    public Guid? DataSourceId { get; set; }
}
