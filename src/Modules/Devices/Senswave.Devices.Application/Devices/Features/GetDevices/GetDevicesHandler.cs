using MassTransit;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Integration.Homes.HomeAccess;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Application.Devices.Features.GetDevices;

internal class GetDevicesHandler(
    IDevicesQueryRepository repository,
    IRequestClient<HomeAccessRequest> homeAccessClient)
    : IQueryHandler<GetDevicesQuery, IList<ListDeviceModel>>
{

    private static string _homeAccessType = "Get";
    public async Task<IResult<IList<ListDeviceModel>>> Handle(GetDevicesQuery request, CancellationToken cancellationToken)
    {
        var userHasAccess = await UserHasAccess(request.UserId, request.HomeId, cancellationToken);
        if (!userHasAccess)
            return Result<IList<ListDeviceModel>>.Failure([GetDevicesErrors.DevicesNotFound]);
        
        var result = await repository
            .GetDevicesWithOperations(request.HomeId, request.Page, request.Size, cancellationToken);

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

    private async Task<bool> UserHasAccess(Guid userId, Guid homeId, CancellationToken cancellationToken)
    {
        var privilegeMessage = await homeAccessClient.GetResponse<HomeAccessResponse>(
            new HomeAccessRequest
            {
                HomeId = homeId,
                UserId = userId,
                SharingType = _homeAccessType
            }, cancellationToken);
        return privilegeMessage.Message.StatusCode == InternalRequestStatus.Success;
    }
}
