using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Widgets.Availability;

namespace Senswave.Devices.Application.Widgets.Features.GetWidgetTypesForOperation;

public class GetWidgetTypesForOperationHandler(
    IOperationAccessService accessService,
    IOperationQueryRepository repository,
    OperationFactory operationFactory,
    ILogger<GetWidgetTypesForOperationHandler> logger) : IQueryHandler<GetWidgetTypesForOperationQuery, List<WidgetTypeAvailability>>
{
    public async Task<Result<List<WidgetTypeAvailability>>> Handle(GetWidgetTypesForOperationQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.OperationId, cancellationToken);

        if (!canDisplay)
            return Result<List<WidgetTypeAvailability>>.Failure(canDisplay.Errors);

        var operation = await repository.GetOperation(request.OperationId, cancellationToken);

        if (operation is null)
        {
            logger.LogWarning("[UserId: {UserId}] [OperationId: {OperationId}] Operation not found.",
                request.UserId,
                request.OperationId);
            return Result<List<WidgetTypeAvailability>>.Failure(GetWidgetTypesForOperationErrors.OperationNotFound);
        }

        var operationResult = operationFactory.Create(operation);

        if (operationResult.IsFailure)
        {
            logger.LogError("[OperationId: {OperationId}] [OperationType: {OperationType}] Failed to create operation when resolving widget types.",
                operation.Id,
                operation.Type);
            return Result<List<WidgetTypeAvailability>>.Failure(operationResult.Errors);
        }

        var availability = WidgetTypeAvailabilityResolver.Resolve(operationResult.Data);

        logger.LogInformation("[UserId: {UserId}] [OperationId: {OperationId}] Resolved available widget types.",
            request.UserId,
            request.OperationId);
        return Result<List<WidgetTypeAvailability>>.Success(availability);
    }
}
