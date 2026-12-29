using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices.Factory;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.Devices.Events;

namespace Senswave.Devices.Application.Operations.Features.DeleteOperation;

public class DeleteOperationHandler(
    TimeProvider timeProvider,
    IOperationAccessService accessService,
    IOperationQueryRepository queryRepository,
    IDeviceQueryRepository deviceQueryRepository,
    DeviceTileFactory deviceTileFactory,
    IOperationCommandRepository commandRepository,
    ILogger<DeleteOperationHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<DeleteOperationCommand>
{
    public async Task<Result> Handle(DeleteOperationCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManage(request.UserId, request.OperationId, cancellationToken);

        if (canManage.IsFailure)
            return Result.Failure(canManage.Errors);

        var deviceId = await queryRepository.GetDeviceIdByOperationId(request.OperationId, cancellationToken);

        var hasWidget = await queryRepository.OperationHasWidget(request.OperationId, cancellationToken);

        if (hasWidget)
        {
            logger.LogWarning("[UserId: {UserId}] [OperationId: {OperationId}] User attempted to delete operation with widgets.",
                request.UserId,
                request.OperationId);
            return Result.Failure(DeleteOperationErrors.WidgetConflict);
        }

        var devices = await deviceQueryRepository.GetDevicesWithTileByOperations([request.OperationId], cancellationToken);
        var usedInDeviceTile = devices.Any(device =>
            deviceTileFactory.Create(device) is { IsSuccess: true } tile &&
            tile.Data.OperationIds.Contains(request.OperationId));

        if (usedInDeviceTile)
        {
            logger.LogWarning("[UserId: {UserId}] [OperationId: {OperationId}] User attempted to delete operation used in device tile.",
                request.UserId,
                request.OperationId);
            return Result.Failure(DeleteOperationErrors.DeviceTileConfilict);
        }

        var result = await commandRepository.DeleteOperation(request.OperationId, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[UserId: {UserId}] [OperationId: {OperationId}] Failed to delete operation.",
                request.UserId,
                request.OperationId);
            return Result.Failure(result.Errors);
        }

        logger.LogInformation("[UserId: {UserId}] [OperationId: {OperationId}] Successfully deleted operation.",
            request.UserId,
            request.OperationId);
        await messageBus.Publish(new DeviceConfigurationChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DeviceId = deviceId,
            OperationId = request.OperationId,
            ChangeType = DeviceConfigurationChangeType.Operations,
            Change = DeviceChangeKind.Deleted
        }, cancellationToken);
        return Result.Success();
    }
}
