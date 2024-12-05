using MassTransit;
using Senswave.Devices.Application.ShareDevices.Features.PostDeviceSharings;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Repositories;
using Senswave.Integration.User;

namespace Senswave.Devices.Application.ShareDevices.Features.GetDeviceSharings;

public class GetDeviceSharingsHandler(
    IDeviceAccessService accessService,
    IDeviceSharingQueryRepository queryRepository,
    IRequestClient<EmailRequest> userClient)
    : IQueryHandler<GetDeviceSharingsQuery, List<DeviceSharingDto>>
{
    public async Task<Result<List<DeviceSharingDto>>> Handle(GetDeviceSharingsQuery request, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.IsOwner(request.UserId, request.DeviceId, cancellationToken);

        if (!isOwner)
            return Result<List<DeviceSharingDto>>.Failure(PostDeviceSharingsErrors.NoAccess);

        var allDeviceSharings = await queryRepository.GetSharingsByDeviceId(request.DeviceId, cancellationToken);

        var friendIds = allDeviceSharings
            .Select(x => x.UserId)
            .ToList();

        var response = await userClient.GetResponse<EmailResponse>(new EmailRequest
        {
            UserIds = friendIds
        }, cancellationToken);

        var idToEmails = response.Message.UserEmails;

        var deviceSharingDtos = new List<DeviceSharingDto>();

        foreach (var deviceSharing in allDeviceSharings)
        {
            deviceSharingDtos.Add(new DeviceSharingDto
            {
                SharingId = deviceSharing.Id,
                SharingType = deviceSharing.SharingType.ToString(),
                FriendEmail = idToEmails[deviceSharing.UserId]
            });
        }

        return Result<List<DeviceSharingDto>>.Success(deviceSharingDtos);
    }
}