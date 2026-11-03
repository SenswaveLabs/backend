using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;

namespace Senswave.Devices.Application.Operations.Features.DisplayOperations;

public class DisplayOperationsHandler(
    IOperationAccessService accessService,
    IOperationQueryRepository repository,
    ILogger<DisplayOperationsHandler> logger) : IQueryHandler<DisplayOperationsQuery, DisplayOperationsModel>
{
    public async Task<Result<DisplayOperationsModel>> Handle(DisplayOperationsQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplayDevice(request.UserId, request.DeviceId, cancellationToken);

        if (!canDisplay)
            return Result<DisplayOperationsModel>.Failure(canDisplay.Errors);

        var totalCount = await repository.CountOperationsByDevice(request.DeviceId, cancellationToken);
        var operations = await repository.GetOperations(request.DeviceId, request.Page, request.Size, cancellationToken);

        if (operations.Count == 0)
        {
            logger.LogInformation("[User: {UserId}] No operations found for device: {DeviceId} on page {Page}.",
                request.UserId,
                request.DeviceId,
                request.Page);
        }

        logger.LogInformation("[User: {UserId}] Retrieved {Count} operations for device: {DeviceId}.",
            request.UserId,
            operations.Count,
            request.DeviceId);
        return Result<DisplayOperationsModel>.Success(new DisplayOperationsModel
        {
            Items = operations,
            Page = request.Page,
            PageSize = request.Size,
            TotalCount = totalCount
        });
    }
}
