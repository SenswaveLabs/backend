using Senswave.Homes.Domain.ShareHomes.Entities;
using Senswave.Homes.Domain.ShareHomes.Repositories;

namespace Senswave.Homes.Application.ShareHomes.Features.AcceptHomeInvitation;

public class AcceptHomeInvitationHandler(
    IHomeSharingCommandRepository repository
    ) : ICommandHandler<AcceptHomeInvitationCommand>
{
    public async Task<Result> Handle(AcceptHomeInvitationCommand request, CancellationToken cancellationToken)
    {
        var invitation = await repository.GetInvitationByPassword(request.UserId, request.Password, cancellationToken);

        if (invitation is null || invitation.FriendId != request.UserId)
            return Result.Failure([AcceptHomeInvitationErrors.InvitationNotFound]);

        var homeSharing = new HomeSharing
        {
            HomeId = invitation.HomeId,
            UserId = invitation.FriendId,
            SharingType = invitation.Type,

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var result = await repository.CreateHomeSharing(homeSharing, cancellationToken);

        if (result.IsFailure)
            return Result.Failure(result.Errors);

        return Result.Success();
    }
}