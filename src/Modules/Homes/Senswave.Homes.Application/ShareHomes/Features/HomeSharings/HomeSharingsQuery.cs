using Senswave.Abstractions.Queries;

namespace Senswave.Homes.Application.ShareHomes.Features.HomeSharings;

public class HomeSharingsQuery : IQuery<IList<HomeSharingsModel>>
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;
}