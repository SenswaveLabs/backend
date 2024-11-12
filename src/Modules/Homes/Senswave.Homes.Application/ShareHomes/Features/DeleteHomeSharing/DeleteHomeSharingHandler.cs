using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.ShareHomes.Repositories;

namespace Senswave.Homes.Application.ShareHomes.Features.DeleteHomeSharing;

public class DeleteHomeSharingHandler(
    IHomeRepository homeRepository,
    IHomeSharingRepository sharingRepository)
    : ICommandHandler<DeleteHomeSharingCommand, Guid>
{
    public async Task<IResult<Guid>> Handle(DeleteHomeSharingCommand request, CancellationToken cancellationToken)
    {
        var homeSharing = await sharingRepository.GetHomeSharing(request.HomeSharingId, cancellationToken);

        if (homeSharing == null)
            return Result<Guid>.Failure([DeleteHomeSharingErrors.HomeSharingNotFound]);

        var home = await homeRepository.GetHome(homeSharing.Home.Id, cancellationToken);

        // Only owner of the home can manage (delete) invitations
        if (home != null && home.OwnerId != request.UserId)
            return Result<Guid>.Failure([DeleteHomeSharingErrors.HomeSharingNotFound]);

        await sharingRepository.DeleteHomeSharing(homeSharing, cancellationToken);

        return Result<Guid>.Success(homeSharing.Id);
    }
}