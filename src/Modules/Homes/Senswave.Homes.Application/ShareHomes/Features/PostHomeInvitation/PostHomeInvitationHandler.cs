using MassTransit;
using Senswave.Homes.Application.Homes.Services;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.ShareHomes.Entities;
using Senswave.Homes.Domain.ShareHomes.Repositories;
using Senswave.Homes.Domain.ShareHomes.Services;
using Senswave.Integration.User;

namespace Senswave.Homes.Application.ShareHomes.Features.PostHomeInvitation;

public class PostHomeInvitationHandler(
    IRequestClient<UserByEmailRequest> userClient,
    IHomeRepository homeRepository,
    IHomeSharingRepository homeSharingRepository,
    IPasswordGeneratorService sharingService)
    : ICommandHandler<PostHomeInvitationCommand, HomeSharingInvitation>
{

    public async Task<IResult<HomeSharingInvitation>> Handle(PostHomeInvitationCommand request, CancellationToken cancellationToken)
    {
        // Check if the User with provided email exist in the database
        var response = await userClient.GetResponse<UserByEmailResponse>(new UserByEmailRequest
        {
            Email = request.FriendEmail
        }, cancellationToken);

        var friend = response.Message.UserId;

        if (friend == null)
            return Result<HomeSharingInvitation>.Failure([PostHomeInvitationErrors.UserNotFound]);

        // Check if home with provided Id exists in the database
        var home = await homeRepository.GetHome(request.OwnerId, request.HomeId, cancellationToken);
        if (home == null)
            return Result<HomeSharingInvitation>.Failure([PostHomeInvitationErrors.HomeNotFound]);

        // If invitation already exists in the database returns its password
        var invitationAlreadyExists =
            await homeSharingRepository.GetInvitation(friend.Value, request.HomeId, request.SharingType!.Value, cancellationToken);

        if (sharingService.IsInvitationValid(invitationAlreadyExists))
            return Result<HomeSharingInvitation>.Success(invitationAlreadyExists!);

        var invitation = new HomeSharingInvitation
        {
            FriendId = friend.Value,
            HomeId = home.Id,
            Password = sharingService.GeneratePassword(),
            Type = request.SharingType.Value,

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        await homeSharingRepository.AddInvitation(invitation, cancellationToken);

        return Result<HomeSharingInvitation>.Success(invitation);
    }


}