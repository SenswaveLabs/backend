using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;

namespace Senswave.Devices.Application.Operations.Features.DisplayOperations;

public class DisplayOperationsHandler(
    IOperationAccessService accessService,
    IOperationQueryRepository repository) : IQueryHandler<DisplayOperationsQuery, IEnumerable<Operation>>
{
    public async Task<Result<IEnumerable<Operation>>> Handle(DisplayOperationsQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplayDevice(request.UserId, request.DeviceId, cancellationToken);

        if (!canDisplay)
            return Result<IEnumerable<Operation>>.Failure(canDisplay.Errors);

        var operations = await repository.GetOperations(request.DeviceId, request.Page, request.Size, cancellationToken);

        if (operations.Count == 0)
            return Result<IEnumerable<Operation>>.Failure([DisplayOperationsErrors.OperationsNotFound]);

        return Result<IEnumerable<Operation>>.Success(operations);
    }
}