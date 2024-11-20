using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Repositories;

namespace Senswave.Devices.Application.Devices.Features.GetDevice;

public class GetDeviceHandler(
    IDevicesQueryRepository repository,
    IDeviceSharingRepository sharingRepository)
    : IQueryHandler<GetDeviceQuery, Device>
{
    public async Task<Result<Device>> Handle(GetDeviceQuery request, CancellationToken cancellationToken)
    {
        var device = await repository.GetDeviceWithOperation(request.UserId, request.DeviceId, cancellationToken);

        if (device == null)
        {
            var deviceSharing = await sharingRepository.GetDeviceSharing(request.DeviceId, request.UserId,
                DeviceSharingType.Get, cancellationToken);
            
            if (deviceSharing == null)
                return Result<Device>.Failure([GetDeviceErrors.DeviceNotFound]);

            device = deviceSharing.Device;
        }

        return Result<Device>.Success(device);
    }
}