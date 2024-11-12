using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.ShareHomes.Entities;
using Senswave.Homes.Domain.ShareHomes.Repositories;

namespace Senswave.Homes.Application.ShareHomes.Features.AcceptHomeInvitation;

public class AcceptHomeInvitationHandler(
    IHomeSharingRepository sharingRepository,
    IHomeRepository homeRepository
    ) : ICommandHandler<AcceptHomeInvitationCommand>
{
    public async Task<IResult> Handle(AcceptHomeInvitationCommand request, CancellationToken cancellationToken)
    {
        var invitation = await sharingRepository.GetInvitationByPassword(request.UserId, request.Password, cancellationToken);

        if (invitation == null)
            return Result.Failure([AcceptHomeInvitationErrors.InvitationNotFound]);

        var home = await homeRepository.GetHome(invitation.HomeId, cancellationToken);
        var homeSharing = new HomeSharing
        {
            Home = home!,
            UserId = request.UserId,
            SharingType = invitation.Type,

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        await sharingRepository.CreateHomeSharing(homeSharing, cancellationToken);
        await sharingRepository.DeleteInvitation(invitation, cancellationToken);

        return Result.Success();
    }
}