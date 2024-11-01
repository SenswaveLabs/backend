using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;

namespace Senswave.Devices.Application.Devices.Features.GetDevices;

internal class GetDevicesHandler(IDevicesQueryRepository repository) : IQueryHandler<GetDevicesQuery, IList<ListDeviceModel>>
{
    public async Task<IResult<IList<ListDeviceModel>>> Handle(GetDevicesQuery request, CancellationToken cancellationToken)
    {
        var result = await repository
            .GetDevicesWithOperations(request.UserId, request.HomeId, request.Page, request.Size, cancellationToken);

        if (result.Count == 0)
            return Result<IList<ListDeviceModel>>.Failure([GetDevicesErrors.DevicesNotFound]);

        var devices = result
            .Select(CreateDeviceModel)
            .ToList();

        return Result<IList<ListDeviceModel>>.Success(devices!);
    }

    private ListDeviceModel CreateDeviceModel(Device device)
    {
        if (device.Tile.Operation is null)
        {
            return new()
            {
                Device = device,
                Tile = device.Tile,
            };
        }

        var lastOperationValue = device.Tile.Operation.OperationValues
            .OrderBy(x => x.ProcessedAtUtc)
            .LastOrDefault();

        if (lastOperationValue is null)
        {
            return new()
            {
                Device = device,
                Tile = device.Tile,
                Operation = device.Tile.Operation
            };
        }

        return new()
        {
            Device = device,
            Tile = device.Tile,
            Operation = device.Tile.Operation,
            OperationValue = lastOperationValue
        };
    }
}
