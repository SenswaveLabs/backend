using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;

namespace Senswave.Devices.Application.Devices.Features.GetDevice;

public class GetDeviceHandler(IDevicesQueryRepository repository): IQueryHandler<GetDeviceQuery, Device>
{
    public async Task<IResult<Device>> Handle(GetDeviceQuery request, CancellationToken cancellationToken)
    {
        var device = await repository.GetDeviceWithOperation(request.UserId, request.DeviceId, cancellationToken);

        if (device == null)
        {
            return Result<Device>.Failure([GetDeviceErrors.DeviceNotFound]);
        }

        return Result<Device>.Success(device);
    }
}