using MassTransit;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Homes.Domain.ShareHomes.Entities;
using Senswave.Homes.Domain.ShareHomes.Repositories;
using Senswave.Homes.Domain.ShareHomes.Services;
using Senswave.Integration.User;

namespace Senswave.Homes.Application.ShareHomes.Features.PostHomeInvitation;

public class PostHomeInvitationHandler(
    IHomeAccessService accessService,
    IRequestClient<UserByEmailRequest> userClient,
    IHomeSharingQueryRepository queryRepository,
    IHomeSharingCommandRepository commandRepository,
    IPasswordGeneratorService sharingService) : ICommandHandler<PostHomeInvitationCommand, HomeSharingInvitation>
{
    public async Task<Result<HomeSharingInvitation>> Handle(PostHomeInvitationCommand request, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.IsOwner(request.OwnerId, request.HomeId, cancellationToken);

        if (!isOwner)
            return Result<HomeSharingInvitation>.Failure(isOwner.Errors);

        var userRequest = new UserByEmailRequest
        {
            Email = request.FriendEmail
        };

        var response = await userClient.GetResponse<UserByEmailResponse>(userRequest, cancellationToken);

        if (response.Message.IsFailure || response.Message.UserId == default)
            return Result<HomeSharingInvitation>.Failure(PostHomeInvitationErrors.UserNotFound);

        if (response.Message.UserId == request.OwnerId)
            return Result<HomeSharingInvitation>.Failure(PostHomeInvitationErrors.UserIsOwner);

        var invitationAlreadyExists = await queryRepository.GetInvitation(
            response.Message.UserId, 
            request.HomeId,
            cancellationToken);

        if (invitationAlreadyExists is not null)
        {
            if (invitationAlreadyExists.Type != request.SharingType)
                return Result<HomeSharingInvitation>.Failure(PostHomeInvitationErrors.InvitationAlreadyExists);

            if (sharingService.IsInvitationValid(invitationAlreadyExists))
                return Result<HomeSharingInvitation>.Success(invitationAlreadyExists!);

            var removeResult = await commandRepository.DeleteHomeSharingInvitation(invitationAlreadyExists, cancellationToken);

            if (removeResult.IsFailure)
                return Result<HomeSharingInvitation>.Failure(removeResult.Errors);
        }

        var invitation = new HomeSharingInvitation
        {
            FriendId = response.Message.UserId,
            HomeId = request.HomeId,
            Password = sharingService.GeneratePassword(),
            Type = request.SharingType,

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var result = await commandRepository.CreateHomeSharingInvitation(invitation, cancellationToken);

        if (result.IsFailure)
            return Result<HomeSharingInvitation>.Failure(result.Errors);

        return Result<HomeSharingInvitation>.Success(invitation);
    }
}