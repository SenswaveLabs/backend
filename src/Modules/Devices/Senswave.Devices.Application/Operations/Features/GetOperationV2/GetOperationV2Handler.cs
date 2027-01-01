using Senswave.Devices.Application.Operations.Features.GetOperation;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;

namespace Senswave.Devices.Application.Operations.Features.GetOperationV2;

public class GetOperationV2Handler(
    IOperationAccessService accessService,
    IOperationQueryRepository repository,
    ILogger<GetOperationV2Handler> logger) : IQueryHandler<GetOperationV2Query, Operation>
{
    public async Task<Result<Operation>> Handle(GetOperationV2Query request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.OperationId, cancellationToken);

        if (!canDisplay)
            return Result<Operation>.Failure(canDisplay.Errors);

        var operation = await repository.GetOperation(request.OperationId, cancellationToken);

        if (operation is null)
        {
            logger.LogWarning("[OperationId: {OperationId}] Operation not found.",
                request.OperationId);
            return Result<Operation>.Failure(GetOperationError.OperationNotFound);
        }

        logger.LogInformation("[OperationId: {OperationId}] Retrieved operation details.",
            request.OperationId);
        return Result<Operation>.Success(operation);
    }
}
