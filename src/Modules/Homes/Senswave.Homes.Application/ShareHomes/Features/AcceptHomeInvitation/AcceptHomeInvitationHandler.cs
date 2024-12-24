using Microsoft.Extensions.Options;
using Senswave.Homes.Domain.Homes.Options;
using Senswave.Homes.Domain.ShareHomes.Entities;
using Senswave.Homes.Domain.ShareHomes.Repositories;

namespace Senswave.Homes.Application.ShareHomes.Features.AcceptHomeInvitation;

public class AcceptHomeInvitationHandler(
    IOptions<HomeOptions> options,
    IHomeSharingQueryRepository queryRepository,
    IHomeSharingCommandRepository repository) : ICommandHandler<AcceptHomeInvitationCommand>
{
    public async Task<Result> Handle(AcceptHomeInvitationCommand request, CancellationToken cancellationToken)
    {
        var invitation = await repository.GetInvitationByPassword(request.UserId, request.Password, cancellationToken);

        if (invitation is null || invitation.FriendId != request.UserId)
            return Result.Failure(AcceptHomeInvitationErrors.InvitationNotFound);

        //TODO: Redis Lock per User

        var currentUserInHome = await queryRepository.CountUsersByHome(invitation.HomeId, cancellationToken);

        if (options.Value.Limits.UsersPerHome <= currentUserInHome)
            return Result.Failure(AcceptHomeInvitationErrors.TooManyUsersInHome);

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