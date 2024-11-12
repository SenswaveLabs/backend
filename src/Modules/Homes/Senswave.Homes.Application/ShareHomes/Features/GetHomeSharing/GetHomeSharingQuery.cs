using Senswave.Abstractions.Queries;

namespace Senswave.Homes.Application.ShareHomes.Features.GetHomeSharing;

public class GetHomeSharingQuery : IQuery<IList<HomeSharingDto>>
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;
}