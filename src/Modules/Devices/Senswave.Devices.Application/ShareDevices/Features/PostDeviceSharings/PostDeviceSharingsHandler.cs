using MassTransit;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Repositories;
using Senswave.Integration.User;

namespace Senswave.Devices.Application.ShareDevices.Features.PostDeviceSharings;

public class PostDeviceSharingsHandler(
    IRequestClient<UserByEmailRequest> userClient,
    IDevicesQueryRepository queryRepository,
    IDeviceSharingRepository sharingRepository)
    : ICommandHandler<PostDeviceSharingsCommand>
{
    public async Task<Result> Handle(PostDeviceSharingsCommand request, CancellationToken cancellationToken)
    {
        // Check if the User with provided email exist in the database
        var response = await userClient.GetResponse<UserByEmailResponse>(new UserByEmailRequest
        {
            Email = request.FriendEmail
        }, cancellationToken);

        var friend = response.Message.UserId;

        if (friend == null)
            return Result.Failure([PostDeviceSharingsErrors.UserNotFound]);

        // Check if every device exists and user is owner of all devices
        var guidToDevice = await CheckPrivilege(request, cancellationToken);

        if (guidToDevice.Keys.Count == 0)
            return Result.Failure([PostDeviceSharingsErrors.DeviceNotFound]);


        var deviceSharings = new List<DeviceSharing>();

        foreach (var deviceSharingItem in request.DeviceSharings)
        {
            deviceSharings.Add(new DeviceSharing
            {
                UserId = friend.Value,
                Device = guidToDevice[deviceSharingItem.DeviceId],
                SharingType = deviceSharingItem.SharingType!.Value,

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            });
        }

        await sharingRepository.SaveSharings(deviceSharings, cancellationToken);

        return Result.Success();
    }

    private async Task<IDictionary<Guid, Device>> CheckPrivilege(PostDeviceSharingsCommand request,
        CancellationToken cancellationToken)
    {
        var deviceIds = request.DeviceSharings
            .Select(x => x.DeviceId)
            .ToList();

        var devices = await queryRepository.GetAllDevicesForIds(deviceIds, request.UserId, cancellationToken);

        if (devices.Count != deviceIds.Count)
            return new Dictionary<Guid, Device>();

        var guidToDevice = new Dictionary<Guid, Device>();

        foreach (var device in devices)
        {
            guidToDevice.Add(device.Id, device);
        }

        return guidToDevice;
    }

}