using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Services;

namespace Senswave.Devices.Application.Operations.Features.GetOperations;

public class GetOperationsHandler(
    IOperationQueryRepository repository,
    IDevicesQueryRepository devicesRepository,
    ISharingService sharingService)
    : IQueryHandler<GetOperationsQuery, IEnumerable<Operation>>
{
    public async Task<Result<IEnumerable<Operation>>> Handle(GetOperationsQuery request, CancellationToken cancellationToken)
    {
        var device = await devicesRepository.GetDevice(request.DeviceId, cancellationToken);
            
        if (device == null)
            return Result<IEnumerable<Operation>>.Failure([GetOperationsErrors.DeviceNotFound]);
        
        var operations = await repository.GetOperations(request.DeviceId, request.Page, request.Size, cancellationToken);

        if (operations.Count == 0 || ! await sharingService.CheckPrivilege(device.Id,
                request.UserId, device.OwnerId, DeviceSharingType.Get, cancellationToken))
        {
            return Result<IEnumerable<Operation>>.Failure([GetOperationsErrors.OperationsNotFound]);
        }

        return Result<IEnumerable<Operation>>.Success(operations);
    }
}