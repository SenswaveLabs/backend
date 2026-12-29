using Senswave.Abstractions.Cryptography;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Homes.Domain.Sharings.Entities;
using Senswave.Homes.Domain.Sharings.Repositories;
using Senswave.Homes.Domain.Sharings.Services;
using Senswave.Integration.User;

namespace Senswave.Homes.Application.Sharings.Features.CreateSharing;

public class CreateSharingHandler(
    IOptionsSnapshot<HomeModuleOptions> options,
    IHomeAccessService accessService,
    IRequestClient<UserByEmailRequest> userClient,
    IHomeSharingCommandRepository commandRepository,
    IPublishMessageBus messageBus,
    ISharingPasswordGeneratorService passwordGeneratorService,
    IPasswordHashingService hashingService,
    TimeProvider timeProvider,
    ILogger<CreateSharingHandler> logger) : ICommandHandler<CreateSharingCommand, CreateSharingDto>
{
    public async Task<Result<CreateSharingDto>> Handle(CreateSharingCommand request, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.IsOwner(request.OwnerId, request.HomeId, cancellationToken);

        if (!isOwner)
            return Result<CreateSharingDto>.Failure(isOwner.Errors);

        // TODO: Max invitations check yes there is a limit for users in home but invitations can be unlimited what can make a problem

        var userRequest = new UserByEmailRequest
        {
            Email = request.FriendEmail
        };

        var response = await userClient.GetResponse<UserByEmailResponse>(userRequest, cancellationToken);

        if (response.Message.IsFailure || response.Message.UserId == default)
        {
            logger.LogWarning("[HomeId: {HomeId}] User for sharing not found by email.", request.HomeId);
            return Result<CreateSharingDto>.Failure(CreateSharingErrors.UserNotFound);
        }

        if (response.Message.UserId == request.OwnerId)
        {
            logger.LogWarning("[HomeId: {HomeId}] User is the owner.", request.HomeId);
            return Result<CreateSharingDto>.Failure(CreateSharingErrors.UserIsOwner);
        }

        var existingSharing = await commandRepository.GetHomeSharingForUser(request.HomeId, response.Message.UserId, cancellationToken);
        if (existingSharing is not null)
        {
            logger.LogWarning("[FriendId: {FriendId}] [HomeId: {HomeId}] Friend is already a member of this home.", response.Message.UserId, request.HomeId);
            return Result<CreateSharingDto>.Failure(CreateSharingErrors.HomeAlreadyShared);
        }

        var expirationSeconds = options.Value.Sharings.InvitationExpiresInSeconds;
        var maxActiveInvitations = options.Value.Sharings.ActiveInvitationsPerOwner;

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var password = passwordGeneratorService.GeneratePassword();
        var hashedPassword = hashingService.HashPassword(password);

        var invitation = new HomeSharingInvitation
        {
            FriendId = response.Message.UserId,
            HomeId = request.HomeId,
            Password = hashedPassword,
            Type = request.SharingType,
            ExpirationTimeUtc = now.AddSeconds(expirationSeconds),
        };

        var result = await commandRepository.CreateHomeSharingInvitation(request.OwnerId, invitation, maxActiveInvitations, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[FriendId: {FriendId}] [HomeId: {HomeId}] Failed to create home sharing invitation.",
                response.Message.UserId,
                request.HomeId);

            return Result<CreateSharingDto>.Failure(result.Errors);
        }

        var dto = new CreateSharingDto()
        {
            Id = invitation.Id,
            Password = password,
            CreatedAtUtc = invitation.CreatedAtUtc,
            ExpiresAtUtc = invitation.ExpirationTimeUtc
        };

        logger.LogInformation("[InvitationId: {InvitationId}] Home sharing invitation created successfully.",
            dto.Id);

        await messageBus.Publish(new HomeChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            HomeId = request.HomeId,
            Resource = HomeChangeResource.SharingInvitations,
            ResourceId = invitation.Id,
            Change = HomeChangeKind.Created,
            TargetUserIds = [request.OwnerId, invitation.FriendId]
        }, cancellationToken);

        return Result<CreateSharingDto>.Success(dto);
    }
}
