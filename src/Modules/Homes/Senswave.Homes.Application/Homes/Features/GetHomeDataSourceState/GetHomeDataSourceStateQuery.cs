using Senswave.Homes.Application.Homes.Models;

namespace Senswave.Homes.Application.Homes.Features.GetHomeDataSourceState;

public class GetHomeDataSourceStateQuery : IQuery<DataSourceModel>
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;
}
