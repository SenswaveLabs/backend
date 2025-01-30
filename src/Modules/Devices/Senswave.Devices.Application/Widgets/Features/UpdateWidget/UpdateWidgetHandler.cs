using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Features.UpdateWidget;

public class UpdateWidgetHandler(
    IWidgetAccessService widgetAccessService,
    IWidgetCommandRepository repository) : ICommandHandler<UpdateWidgetCommand>
{
    public async Task<Result> Handle(UpdateWidgetCommand request, CancellationToken cancellationToken)
    {
        var canManage = await widgetAccessService.CanManage(request.OwnerId, request.WidgetId, cancellationToken);

        if (!canManage)
            return Result<Widget>.Failure(canManage.Errors);

        var widget = await repository.GetWidget(request.WidgetId, cancellationToken);

        if (widget is null)
            return Result.Failure([UpdateWidgetErrors.WidgetNotFound]);

        //TODO: To fix
        //var nameChangeResult = NameToChange(widget, dashboard, request, cancellationToken);

        //if (nameChangeResult.IsFailure)
        //    return nameChangeResult;

        if (request.OperationId != default && widget.Operation.Id != request.OperationId)
        {
            var operation = await repository.GetOperationWithDevice(request.OperationId, cancellationToken);

            if (operation == null)
                return Result.Failure([UpdateWidgetErrors.OperationNotFound]);

            if (operation.Type != widget.Operation.Type)
                return Result.Failure(UpdateWidgetErrors.OperationTypeConflict);

            if (operation.Device.Id != widget.Operation.DeviceId)
                return Result.Failure([UpdateWidgetErrors.OperationDashboardConflict]);

            widget.Operation = operation;
        }

        var result = await WidgetAttrToChange(widget, request, request);

        if (result.IsFailure)
            return result;

        var saveResult = await repository.UpdateWidget(widget, cancellationToken);

        if (saveResult.IsFailure)
            return Result.Failure(result.Errors);

        return Result.Success();
    }

    private Result NameToChange(Widget widget, Dashboard dashboard, UpdateWidgetCommand command, CancellationToken cancellationToken)
    {
        //TODO: To fix
        //if (string.IsNullOrEmpty(command.Name))
        //    return Result.Success();

        //if (widget.Layout.Name == command.Name)
        //    return Result.Success();

        //var widgetExists = dashboard.WidgetsPositions.FirstOrDefault(x => x.Layout.Name == command.Name);

        //if (widgetExists != null)
        //    return Result<Widget>.Failure([UpdateWidgetErrors.NameAlreadyUsed]);

        //widget.Layout.Name = command.Name;
        //return Result.Success();

        return Result.Success();
    }

    private async Task<Result<Widget>> WidgetAttrToChange(Widget widget, UpdateWidgetCommand command, UpdateWidgetCommand request)
    {
        //if (!string.IsNullOrEmpty(command.Icon))
        //    widget.Layout.Icon = command.Icon;

        //if (!string.IsNullOrEmpty(command.WidgetConfiguration))
        //{
        //    var configurationValidation = await widgetService.Validate(widget.Type, request.WidgetConfiguration, widget.Operation.Type);

        //    if (!configurationValidation.IsSuccess)
        //        return Result<Widget>.Failure(configurationValidation.Errors);

        //    widget.Configuration = command.WidgetConfiguration;
        //}

        //return Result<Widget>.Success(widget);

        return Result<Widget>.Success(widget);
    }
}