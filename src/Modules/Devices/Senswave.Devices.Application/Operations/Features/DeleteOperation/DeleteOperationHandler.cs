using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Application.Operations.Features.DeleteOperation;

public class DeleteOperationHandler(IOperationQueryRepository queryRepository,
                                    IOperationCommandRepository commandRepository,
                                    IWidgetQueryRepository widgetQueryRepository)
    : ICommandHandler<DeleteOperationCommand>
{
    public async Task<IResult> Handle(DeleteOperationCommand request, CancellationToken cancellationToken)
    {
        // Can not delete operation if it is not exists
        var operation = await queryRepository.GetOperation(request.OwnerId, request.OperationId, cancellationToken);

        if (operation == null)
            return Result.Failure([DeleteOperationErrors.OperationNotFound]);
        
        // Operation may be deleted only if is not connected with widget.
        var widgetExists = await widgetQueryRepository.ExistsWidgetWithOperation(
            request.OwnerId, request.OperationId, cancellationToken);
        
        if (widgetExists)
            return Result.Failure([DeleteOperationErrors.WidgetConflict]);

        await commandRepository.RemoveOperation(operation, cancellationToken);

        return Result.Success();
    }
}