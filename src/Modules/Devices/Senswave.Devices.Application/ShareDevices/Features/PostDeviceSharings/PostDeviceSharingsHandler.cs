using MassTransit;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.ShareDevices.Repositories;
using Senswave.Integration.Homes.HomeShared;
using Senswave.Integration.User;

namespace Senswave.Devices.Application.ShareDevices.Features.PostDeviceSharings;

public class PostDeviceSharingsHandler(
    IDeviceAccessService accessService,
    IRequestClient<UserByEmailRequest> userIdRequestClient,
    IRequestClient<HomeSharedRequest> isHomeSharedRequestClient,
    IDeviceSharingCommandRepository commandRepository,
    IDeviceSharingQueryRepository queryRepository)
    : ICommandHandler<PostDeviceSharingsCommand>
{
    public async Task<Result> Handle(PostDeviceSharingsCommand request, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.IsOwner(request.UserId, request.DeviceId, cancellationToken);

        if (!isOwner)
            return Result.Failure(PostDeviceSharingsErrors.NoAccess);

        var friendIdRequest = new UserByEmailRequest
        {
            Email = request.FriendEmail
        };

        var friendIdResponse = await userIdRequestClient.GetResponse<UserByEmailResponse>(friendIdRequest, cancellationToken);

        if (friendIdResponse.Message.IsFailure)
            return Result.Failure(PostDeviceSharingsErrors.UserNotFound);

        if (friendIdResponse.Message.UserId == request.UserId)
            return Result.Failure(PostDeviceSharingsErrors.SelfSharing);

        var homeId = await queryRepository.GetHomeReferenceIdByDeviceId(request.DeviceId, cancellationToken);

        if (homeId == default)
            return Result.Failure(PostDeviceSharingsErrors.HomeNotFound);

        var homeSharedRequest = new HomeSharedRequest
        {
            UserId = friendIdResponse.Message.UserId,
            HomeId = homeId
        };

        var isHomeSharedRequest = await isHomeSharedRequestClient.GetResponse<HomeSharedResponse>(homeSharedRequest, cancellationToken);

        if (isHomeSharedRequest.Message.IsFailure)
            return Result.Failure(PostDeviceSharingsErrors.HomeNotShared);
 
        var result = await commandRepository.CreateDeviceSharing(friendIdResponse.Message.UserId, request.DeviceId, request.SharingType, cancellationToken);

        if (!result)
            return Result.Failure(PostDeviceSharingsErrors.SharingCreationFailed);

        return Result.Success();
    }
}