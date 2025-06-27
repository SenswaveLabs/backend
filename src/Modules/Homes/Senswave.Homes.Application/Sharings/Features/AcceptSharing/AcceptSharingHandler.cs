using Microsoft.Extensions.Options;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Sharings.Entities;
using Senswave.Homes.Domain.Sharings.Repositories;

namespace Senswave.Homes.Application.Sharings.Features.AcceptSharing;

public class AcceptSharingHandler(
    IOptionsSnapshot<HomeModuleOptions> options,
    IHomeSharingQueryRepository queryRepository,
    IHomeSharingCommandRepository repository) : ICommandHandler<AcceptSharingCommand>
{
    public async Task<Result> Handle(AcceptSharingCommand request, CancellationToken cancellationToken)
    {
        var invitation = await repository.GetInvitationByPassword(request.UserId, request.Password, cancellationToken);

        if (invitation is null || invitation.FriendId != request.UserId)
            return Result.Failure(AcceptSharingErrors.InvitationNotFound);

        if (invitation.ExpirationTimeUtc < DateTime.UtcNow)
        {
            await repository.DeleteSharingInvitation(invitation, cancellationToken);

            return Result.Failure(AcceptSharingErrors.InvitationExpired);
        }

        //TODO: Redis Lock per User

        var currentUserInHome = await queryRepository.CountUsersByHome(invitation.HomeId, cancellationToken);

        if (options.Value.Limits.UsersPerHome <= currentUserInHome)
            return Result.Failure(AcceptSharingErrors.TooManyUsersInHome);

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