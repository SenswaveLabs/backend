using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.ShareHomes.Entities;
using Senswave.Homes.Domain.ShareHomes.Enums;

namespace Senswave.Homes.Domain.ShareHomes.Repositories;

public interface IHomeSharingRepository
{
    Task<bool> UserCanReadHome(Guid userId, Guid homeId, HomeSharingType? lowestHomeSharingType, CancellationToken cancellationToken);
    Task<bool> HomeHasBroker(Guid homeId);

    Task AddInvitation(HomeSharingInvitation invitation, CancellationToken cancellationToken);

    Task<HomeSharingInvitation?> GetInvitation(Guid friendId, Guid homeId, HomeSharingType type, CancellationToken cancellationToken);

    Task<IList<HomeSharing>> GetSharingUsers(Guid homeId, CancellationToken cancellationToken);

    Task<HomeSharingInvitation?> GetInvitationByPassword(Guid userId, string password,
        CancellationToken cancellationToken);

    Task CreateHomeSharing(HomeSharing homeSharing, CancellationToken cancellationToken);

    Task DeleteInvitation(HomeSharingInvitation invitation, CancellationToken cancellationToken);

    Task<HomeSharing?> GetHomeSharing(Guid homeSharingId, CancellationToken cancellationToken);

    Task DeleteHomeSharing(HomeSharing homeSharing, CancellationToken cancellationToken);

    Task<List<HomeSharing>> GetAllHomeSharingToUser(Guid userId, HomeSharingType privilege, CancellationToken cancellationToken);

    Task<HomeSharing?> GetHomeSharingByHomeAndUser(Guid homeId, Guid userId, HomeSharingType privilege,
        CancellationToken cancellationToken);
}
