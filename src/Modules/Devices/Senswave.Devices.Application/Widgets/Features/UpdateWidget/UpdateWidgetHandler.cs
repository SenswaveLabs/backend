using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Widgets.Factory;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Integration.Devices.Events;

namespace Senswave.Devices.Application.Widgets.Features.UpdateWidget;

public class UpdateWidgetHandler(
    TimeProvider timeProvider,
    WidgetFactory factory,
    IWidgetAccessService accessService,
    IWidgetCommandRepository repository,
    ILogger<UpdateWidgetHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<UpdateWidgetCommand>
{
    public async Task<Result> Handle(UpdateWidgetCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManage(request.UserId, request.WidgetId, cancellationToken);

        if (!canManage)
            return Result.Failure(canManage.Errors);

        var widget = await repository.GetWidget(request.WidgetId, cancellationToken);

        if (widget?.Operation is null)
        {
            logger.LogWarning("[UserId: {UserId}] [WidgetId: {WidgetId}] Widget not found.",
                request.UserId,
                request.WidgetId);
            return Result.Failure(UpdateWidgetErrors.WidgetNotFound);
        }

        var name = request.Name ?? widget.Name;

        if (name != widget.Name && await repository.WidgetNameUsed(widget.OperationId, name, cancellationToken))
        {
            logger.LogWarning("[WidgetId: {WidgetId}] Widget name is already used.", widget.Id);
            return Result.Failure(UpdateWidgetErrors.WidgetNameAlreadyUsed);
        }

        var configuration = request.Configuration ?? widget.Configuration;

        var validationResult = await factory.TryInitialize(widget.Operation, name, widget.Type, configuration);

        if (validationResult.IsFailure)
            return Result.Failure(validationResult.Errors);

        widget.Name = name;
        widget.Configuration = configuration;
        widget.Enabled = request.Enabled ?? widget.Enabled;

        var updateResult = await repository.UpdateWidget(widget, cancellationToken);

        if (updateResult.IsFailure)
        {
            logger.LogError("[WidgetId: {WidgetId}] Failed to update widget.", widget.Id);
            return Result.Failure(UpdateWidgetErrors.FailedToUpdateWidget, updateResult.Errors);
        }

        await messageBus.Publish(new DeviceConfigurationChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DeviceId = widget.Operation.DeviceId,
            WidgetId = widget.Id,
            ChangeType = DeviceConfigurationChangeType.Widgets,
            Change = DeviceChangeKind.Updated
        }, cancellationToken);

        logger.LogInformation("[UserId: {UserId}] [WidgetId: {WidgetId}] Widget updated.",
            request.UserId,
            widget.Id);
        return Result.Success();
    }
}
