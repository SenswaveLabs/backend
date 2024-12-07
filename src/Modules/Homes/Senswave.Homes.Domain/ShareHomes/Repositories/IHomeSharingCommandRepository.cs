using Senswave.Abstractions.Resulting;
using Senswave.Homes.Domain.ShareHomes.Entities;

namespace Senswave.Homes.Domain.ShareHomes.Repositories;

public interface IHomeSharingCommandRepository
{
    Task<Result> CreateHomeSharing(HomeSharing homeSharing, CancellationToken cancellationToken);

    Task<Result> DeleteHomeSharing(HomeSharing homeSharing, CancellationToken cancellationToken);

    Task<Result> CreateHomeSharingInvitation(HomeSharingInvitation invitation, CancellationToken cancellationToken);

    Task<HomeSharing?> GetHomeSharing(Guid homeSharingId, CancellationToken cancellationToken);

    Task<HomeSharingInvitation?> GetInvitationByPassword(Guid userId, string password, CancellationToken cancellationToken);

    Task<Result> DeleteHomeSharingInvitation(HomeSharingInvitation invitationAlreadyExists, CancellationToken cancellationToken);
}
