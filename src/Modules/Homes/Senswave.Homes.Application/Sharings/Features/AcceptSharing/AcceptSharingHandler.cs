using Senswave.Abstractions.Cryptography;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Sharings.Entities;
using Senswave.Homes.Domain.Sharings.Repositories;

namespace Senswave.Homes.Application.Sharings.Features.AcceptSharing;

public class AcceptSharingHandler(
    IOptionsSnapshot<HomeModuleOptions> options,
    IHomeSharingCommandRepository repository,
    IPublishMessageBus messageBus,
    IPasswordHashingService hashingService,
    TimeProvider timeProvider,
    ILogger<AcceptSharingHandler> logger) : ICommandHandler<AcceptSharingCommand>
{
    public async Task<Result> Handle(AcceptSharingCommand request, CancellationToken cancellationToken)
    {
        var invitations = await repository.GetInvitationsByUser(request.UserId, cancellationToken);

        if (invitations.Count == 0)
        {
            logger.LogWarning("[UserId: {UserId}] No active invitations.", request.UserId);
            return Result.Failure(AcceptSharingErrors.NoActiveInvitations);
        }

        foreach (var invitation in invitations)
        {
            var isValid = hashingService.VerifyPassword(invitation.Password, request.Password);

            if (isValid)
                return await AcceptInvitation(invitation, cancellationToken);
        }

        return Result.Failure(AcceptSharingErrors.InvitationNotFound);
    }

    private async Task<Result> AcceptInvitation(HomeSharingInvitation invitation, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        if (invitation.ExpirationTimeUtc < now)
        {
            var deleteResult = await repository.DeleteSharingInvitation(invitation, cancellationToken);
            if (deleteResult.IsFailure)
                return deleteResult;

            var expiredRecipients = invitation.Home is null
                ? new[] { invitation.FriendId }
                : [invitation.Home.OwnerId, invitation.FriendId];

            await messageBus.Publish(new HomeChangedEvent
            {
                OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
                HomeId = invitation.HomeId,
                Resource = HomeChangeResource.SharingInvitations,
                ResourceId = invitation.Id,
                Change = HomeChangeKind.Deleted,
                TargetUserIds = expiredRecipients
            }, cancellationToken);
            logger.LogError("[InvitationId: {InvitationId}] Invitation expired.", invitation.Id);
            return Result.Failure(AcceptSharingErrors.InvitationExpired);
        }

        if (invitation.Home is null)
            return Result.Failure(AcceptSharingErrors.InvitationNotFound);

        var recipients = new[] { invitation.Home.OwnerId, invitation.FriendId };

        var homeSharing = new HomeSharing
        {
            HomeId = invitation.HomeId,
            UserId = invitation.FriendId,
            SharingType = invitation.Type,
        };

        var result = await repository.CreateHomeSharing(homeSharing, options.Value.Limits.UsersPerHome, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[UserId: {UserId}] [HomeId: {HomeId}] Failed to create home sharing.", invitation.FriendId, invitation.HomeId);
            return Result.Failure(result.Errors);
        }

        logger.LogInformation("[HomeSharingId: {HomeSharingId}] Home sharing created successfully.", homeSharing.Id);

        await messageBus.Publish(new HomeChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            HomeId = invitation.HomeId,
            Resource = HomeChangeResource.SharingInvitations,
            ResourceId = invitation.Id,
            Change = HomeChangeKind.Deleted,
            TargetUserIds = recipients
        }, cancellationToken);
        await messageBus.Publish(new HomeChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            HomeId = invitation.HomeId,
            Resource = HomeChangeResource.Sharings,
            ResourceId = homeSharing.Id,
            Change = HomeChangeKind.Created,
            TargetUserIds = recipients
        }, cancellationToken);
        await messageBus.Publish(new HomeChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            HomeId = invitation.HomeId,
            Resource = HomeChangeResource.Topology,
            Change = HomeChangeKind.Created,
            TargetUserIds = [invitation.FriendId]
        }, cancellationToken);

        return Result.Success();
    }
}
