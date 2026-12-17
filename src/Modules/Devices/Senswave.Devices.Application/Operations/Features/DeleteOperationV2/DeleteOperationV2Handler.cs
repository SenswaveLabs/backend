using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Services;

namespace Senswave.Devices.Application.Operations.Features.DeleteOperationV2;

public class DeleteOperationV2Handler(
    IOperationAccessService accessService,
    IOperationCommandRepository commandRepository,
    IDeleteEventsPublisher eventsPublisher,
    ILogger<DeleteOperationV2Handler> logger) : ICommandHandler<DeleteOperationV2Command>
{
    public async Task<Result> Handle(DeleteOperationV2Command request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManage(request.UserId, request.OperationId, cancellationToken);

        if (canManage.IsFailure)
            return Result.Failure(canManage.Errors);

        var deleted = await commandRepository.DeleteOperationWithDependents(request.OperationId, cancellationToken);

        if (deleted.IsFailure)
        {
            logger.LogError("[User: {userId}] [Operation: {operationId}] Failed to delete operation.",
                request.UserId,
                request.OperationId);
            return Result.Failure(deleted.Errors);
        }

        logger.LogInformation("[User: {userId}] [Operation: {operationId}] Operation deleted with {count} widgets.",
            request.UserId,
            request.OperationId,
            deleted.Data.DeletedWidgetIds.Count);

        await eventsPublisher.OperationDeleted(deleted.Data, cancellationToken);
        return Result.Success();
    }
}
