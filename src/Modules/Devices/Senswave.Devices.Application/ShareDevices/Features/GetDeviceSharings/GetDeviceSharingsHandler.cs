using MassTransit;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.ShareDevices.Repositories;
using Senswave.Integration.User;

namespace Senswave.Devices.Application.ShareDevices.Features.GetDeviceSharings;

public class GetDeviceSharingsHandler(
    IDevicesQueryRepository devicesQueryRepository,
    IDeviceSharingRepository sharingRepository,
    IRequestClient<EmailRequest> userClient)
    : IQueryHandler<GetDeviceSharingsQuery, IList<DeviceSharingDto>>
{
    public async Task<Result<IList<DeviceSharingDto>>> Handle(GetDeviceSharingsQuery request, CancellationToken cancellationToken)
    {
        // Check if device exists in the system and user is the owner of the entity
        var device =
            await devicesQueryRepository.GetDevice(request.UserId, request.DeviceId, cancellationToken);

        if (device == null)
            return Result<IList<DeviceSharingDto>>.Failure([GetDeviceSharingsErrors.DeviceNotFound]);

        var allDeviceSharings = await sharingRepository.GetAllDeviceSharings(device.Id, cancellationToken);

        var friendIds = allDeviceSharings
            .Select(x => x.UserId)
            .ToList();

        // Get User Emails to make HomeSharings more readable for humans
        var response = await userClient.GetResponse<EmailResponse>(new EmailRequest
        {
            UserIds = friendIds
        }, cancellationToken);

        var idToEmails = response.Message.UserEmails;

        var deviceSharingDtos = new List<DeviceSharingDto>();

        // Format data
        foreach (var deviceSharing in allDeviceSharings)
        {
            deviceSharingDtos.Add(new DeviceSharingDto
            {
                SharingId = deviceSharing.Id,
                SharingType = deviceSharing.SharingType.ToString(),
                FriendEmail = idToEmails[deviceSharing.UserId]
            });
        }
        return Result<IList<DeviceSharingDto>>.Success(deviceSharingDtos);
    }
}