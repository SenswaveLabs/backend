using Senswave.Abstractions.Queries;

namespace Senswave.Homes.Application.ShareHomes.Features.GetHomeSharings;

public class GetHomeSharingsQuery : IQuery<IList<HomeSharingModel>>
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;
}