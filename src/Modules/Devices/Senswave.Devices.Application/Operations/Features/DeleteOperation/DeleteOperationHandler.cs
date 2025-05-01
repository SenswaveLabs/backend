using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;

namespace Senswave.Devices.Application.Operations.Features.DeleteOperation;

public class DeleteOperationHandler(
    IOperationAccessService accessService,
    IOperationQueryRepository queryRepository,
    IOperationCommandRepository commandRepository) : ICommandHandler<DeleteOperationCommand>
{
    public async Task<Result> Handle(DeleteOperationCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManage(request.UserId, request.OperationId, cancellationToken);

        if (canManage.IsFailure)
            return Result.Failure(canManage.Errors);
        
        var hasWidget = await queryRepository.OperationHasWidget(request.OperationId, cancellationToken);
        
        if (hasWidget)
            return Result.Failure(DeleteOperationErrors.WidgetConflict);

        var usedInDeviceTile = await queryRepository.OperationHasDeviceTile(request.OperationId, cancellationToken);

        if (usedInDeviceTile)
            return Result.Failure(DeleteOperationErrors.DeviceTileConfilict);

        var result = await commandRepository.DeleteOperation(request.OperationId, cancellationToken);

        if (result.IsFailure)
            return Result.Failure(result.Errors);

        return Result.Success();
    }
}