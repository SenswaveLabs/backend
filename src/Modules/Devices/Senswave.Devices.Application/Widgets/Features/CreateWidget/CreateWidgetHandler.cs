using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices.Options;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Factory;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Integration.Devices.Events;

namespace Senswave.Devices.Application.Widgets.Features.CreateWidget;

public class CreateWidgetHandler(
    TimeProvider timeProvider,
    WidgetFactory factory,
    IWidgetAccessService widgetAccessService,
    IWidgetCommandRepository repository,
    IOptions<DevicesOptions> options,
    ILogger<CreateWidgetHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<CreateWidgetCommand, Widget>
{
    public async Task<Result<Widget>> Handle(CreateWidgetCommand request, CancellationToken cancellationToken)
    {
        var operation = await repository.GetOperationWithDevice(request.OperationId, cancellationToken);

        if (operation == null)
        {
            logger.LogWarning("[OperationId: {OperationId}] Operation not found when creating widget.", request.OperationId);
            return Result<Widget>.Failure(CreateWidgetErrors.OperationNotFound);
        }

        var canManage = await widgetAccessService.CanManageDevice(
            request.UserId, operation.DeviceId, CreateWidgetErrors.OperationNotFound, cancellationToken);

        if (!canManage)
        {
            return Result<Widget>.Failure(canManage.Errors);
        }

        var nameUsed = await repository.WidgetNameUsed(request.OperationId, request.Name, cancellationToken);

        if (nameUsed)
        {
            logger.LogWarning("[DeviceId: {DeviceId}] Widget name is already used.", operation.DeviceId);
            return Result<Widget>.Failure(CreateWidgetErrors.WidgetNameAlreadyUsed);
        }

        var widgetsCount = await repository.CountWidgetsByOperation(request.OperationId, cancellationToken);

        if (options.Value.Limits.WidgetsPerOperation <= widgetsCount)
        {
            logger.LogWarning("[OperationId: {OperationId}] Widgets limit reached.", request.OperationId);
            return Result<Widget>.Failure(CreateWidgetErrors.WidgetsLimitReached);
        }

        var widgetResult = await factory.TryInitialize(operation, request.Name, request.Type, request.Configuration);

        if (widgetResult.IsFailure)
        {
            logger.LogError("[DeviceId: {DeviceId}] [OperationId: {OperationId}] Failed to create widget for device.",
                operation.DeviceId,
                operation.Id);

            return Result<Widget>.Failure(widgetResult.Errors);
        }

        var result = await repository.CreateWidget(widgetResult.Data, cancellationToken);

        if (!result.IsSuccess)
        {
            logger.LogError("[DeviceId: {DeviceId}] [OperationId: {OperationId}] Failed to save widget.",
                operation.DeviceId,
                operation.Id);

            return Result<Widget>.Failure(CreateWidgetErrors.FailedToSaveWidget, result.Errors);
        }

        logger.LogInformation("[DeviceId: {DeviceId}] [OperationId: {OperationId}] [WidgetId: {WidgetId}] Widget created successfully.",
            operation.DeviceId,
            operation.Id,
            widgetResult.Data.Id);
        await messageBus.Publish(new DeviceConfigurationChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DeviceId = operation.DeviceId,
            WidgetId = widgetResult.Data.Id,
            ChangeType = DeviceConfigurationChangeType.Widgets,
            Change = DeviceChangeKind.Created
        }, cancellationToken);
        return Result<Widget>.Success(widgetResult.Data);
    }
}
