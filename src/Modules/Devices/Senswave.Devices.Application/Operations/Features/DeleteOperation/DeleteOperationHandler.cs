using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.Automations.RemoveOperations;
using Senswave.Integration.Devices.Events;

namespace Senswave.Devices.Application.Operations.Features.DeleteOperation;

public class DeleteOperationHandler(
    TimeProvider timeProvider,
    IOperationAccessService accessService,
    IOperationQueryRepository queryRepository,
    IRequestClient<RemoveOperationsFromAutomationsRequest> removeFromAutomationsClient,
    IDeviceContentService contentService,
    ILogger<DeleteOperationHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<DeleteOperationCommand>
{
    public async Task<Result> Handle(DeleteOperationCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManage(request.UserId, request.OperationId, cancellationToken);

        if (canManage.IsFailure)
            return Result.Failure(canManage.Errors);

        var operation = await queryRepository.GetOperation(request.OperationId, cancellationToken);

        if (operation is null)
        {
            logger.LogWarning("[OperationId: {OperationId}] Operation not found before deletion.", request.OperationId);
            return Result.Failure(DeleteOperationErrors.OperationNotFound);
        }

        var automationsResponse = await removeFromAutomationsClient
            .GetResponse<RemoveOperationsFromAutomationsResponse>(
                new RemoveOperationsFromAutomationsRequest { OperationIdToName = new() { [operation.Id] = operation.Name } },
                cancellationToken);

        if (automationsResponse.Message.IsFailure)
        {
            logger.LogError("[OperationId: {OperationId}] Failed to remove operation from automations.", operation.Id);
            return Result.Failure(automationsResponse.Message.Error);
        }

        var removal = await contentService.RemoveOperation(operation.DeviceId, operation.Id, cancellationToken);

        if (removal.IsFailure)
        {
            logger.LogWarning("[OperationId: {OperationId}] Failed to delete operation.", operation.Id);
            return Result.Failure(removal.Errors);
        }

        logger.LogInformation("[OperationId: {OperationId}] Successfully deleted operation.", operation.Id);

        var occurredAtUtc = timeProvider.GetUtcNow().UtcDateTime;

        await messageBus.Publish(new DeviceConfigurationChangedEvent
        {
            OccurredAtUtc = occurredAtUtc,
            DeviceId = operation.DeviceId,
            OperationId = operation.Id,
            ChangeType = DeviceConfigurationChangeType.Operations,
            Change = DeviceChangeKind.Deleted
        }, cancellationToken);

        foreach (var widgetId in removal.Data.WidgetIds)
        {
            await messageBus.Publish(new DeviceConfigurationChangedEvent
            {
                OccurredAtUtc = occurredAtUtc,
                DeviceId = operation.DeviceId,
                WidgetId = widgetId,
                ChangeType = DeviceConfigurationChangeType.Widgets,
                Change = DeviceChangeKind.Deleted
            }, cancellationToken);
        }

        foreach (var dashboardId in removal.Data.ChangedDashboardIds)
        {
            await messageBus.Publish(new DeviceConfigurationChangedEvent
            {
                OccurredAtUtc = occurredAtUtc,
                DeviceId = operation.DeviceId,
                DashboardId = dashboardId,
                ChangeType = DeviceConfigurationChangeType.Dashboards,
                Change = DeviceChangeKind.Updated
            }, cancellationToken);
        }

        if (removal.Data.DeviceReset)
        {
            await messageBus.Publish(new DeviceConfigurationChangedEvent
            {
                OccurredAtUtc = occurredAtUtc,
                DeviceId = operation.DeviceId,
                ChangeType = DeviceConfigurationChangeType.Metadata,
                Change = DeviceChangeKind.Updated
            }, cancellationToken);
        }

        return Result.Success();
    }
}
