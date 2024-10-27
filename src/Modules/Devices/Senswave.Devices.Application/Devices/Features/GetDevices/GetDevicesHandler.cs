using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;

namespace Senswave.Devices.Application.Devices.Features.GetDevices;

internal class GetDevicesHandler(
    IDevicesQueryRepository repository, 
    IDeviceTileDataAssembler dataAssembler) : IQueryHandler<GetDevicesQuery, IList<DeviceModel>>
{
    public async Task<IResult<IList<DeviceModel>>> Handle(GetDevicesQuery request, CancellationToken cancellationToken)
    {
        var result = await repository
            .GetDevicesWithOperations(request.UserId, request.HomeId, request.Page, request.Size, cancellationToken);

        if (result.Count == 0)
            return Result<IList<DeviceModel>>.Failure([GetDevicesErrors.DevicesNotFound]);

        var devices = result
            .Select(CreateDeviceModel)
            .ToList();

        return Result<IList<DeviceModel>>.Success(devices!);
    }

    private DeviceModel CreateDeviceModel(Device device)
    {
        var assemblyResult = dataAssembler.Assemble(device);

        if (assemblyResult.IsSuccess)
        {
            return new()
            {
                Device = device,
                Data = assemblyResult.Data,
            };
        }

        return new()
        {
            Device = device,
            FaildToCalculateData = true
        };
    }
}
