using MassTransit;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.ShareDevices.Repositories;
using Senswave.Integration.Homes.HomeShared;
using Senswave.Integration.User;

namespace Senswave.Devices.Application.ShareDevices.Features.PutDeviceSharings;

public class PutDeviceSharingsHandler(
    IDeviceAccessService accessService,
    IRequestClient<UserByEmailRequest> userIdRequestClient,
    IRequestClient<HomeSharedRequest> isHomeSharedRequestClient,
    IDeviceSharingCommandRepository commandRepository,
    IDeviceSharingQueryRepository queryRepository) : ICommandHandler<PutDeviceSharingsCommand>
{
    public async Task<Result> Handle(PutDeviceSharingsCommand request, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.IsOwner(request.UserId, request.DeviceId, cancellationToken);

        if (!isOwner)
            return Result.Failure(PutDeviceSharingsErrors.NoAccess);

        var friendIdRequest = new UserByEmailRequest
        {
            Email = request.FriendEmail
        };

        var friendIdResponse = await userIdRequestClient.GetResponse<UserByEmailResponse>(friendIdRequest, cancellationToken);

        if (friendIdResponse.Message.IsFailure)
            return Result.Failure(PutDeviceSharingsErrors.UserNotFound);

        if (friendIdResponse.Message.UserId == request.UserId)
            return Result.Failure(PutDeviceSharingsErrors.SelfSharing);

        var device = await queryRepository.GetDevice(request.DeviceId, cancellationToken);

        if (device is null)
            return Result.Failure(PutDeviceSharingsErrors.DeviceNotFound);

        var homeSharedRequest = new HomeSharedRequest
        {
            UserId = friendIdResponse.Message.UserId,
            HomeId = device.HomeReferenceId
        };

        var isHomeSharedRequest = await isHomeSharedRequestClient.GetResponse<HomeSharedResponse>(homeSharedRequest, cancellationToken);

        if (isHomeSharedRequest.Message.IsFailure)
            return Result.Failure(PutDeviceSharingsErrors.HomeNotShared);

        var result = await commandRepository.CreateOrUpdateDeviceSharing(friendIdResponse.Message.UserId, request.DeviceId, request.SharingType, cancellationToken);

        if (!result)
            return Result.Failure(PutDeviceSharingsErrors.SharingCreationFailed);

        return Result.Success();
    }
}