using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Devices.Domain.Widgets.ValueObjects;

namespace Senswave.Devices.Application.Widgets.Features.UpdateWidget;

public class UpdateWidgetHandler(
    IWidgetAccessService widgetAccessService,
    IWidgetCommandRepository repository,
    IWidgetConfigurationValidator widgetConfigurationValidator) : ICommandHandler<UpdateWidgetCommand>
{
    public async Task<Result> Handle(UpdateWidgetCommand request, CancellationToken cancellationToken)
    {
        var canManage = await widgetAccessService.CanManage(request.OwnerId, request.WidgetId, cancellationToken);

        if (!canManage)
            return Result<Widget>.Failure(canManage.Errors);

        var widget = await repository.GetWidget(request.WidgetId, cancellationToken);

        if (widget is null)
            return Result.Failure([UpdateWidgetErrors.WidgetNotFound]);

        var dashboard = await repository.GetDashboard(widget.DashboardId, cancellationToken);

        if (dashboard is null)
            return Result.Failure(UpdateWidgetErrors.DashboardNotFound);

        var nameChangeResult = NameToChange(widget, dashboard, request, cancellationToken);

        if (nameChangeResult.IsFailure)
            return nameChangeResult;

        if (request.OperationId != default && widget.Operation.Id != request.OperationId)
        {
            var operation = await repository.GetOperationWithDevice(request.OperationId, cancellationToken);

            if (operation == null)
                return Result.Failure([UpdateWidgetErrors.OperationNotFound]);

            if (operation.OperationType != widget.Operation.OperationType)
                return Result.Failure(UpdateWidgetErrors.OperationTypeConflict);

            if (operation.Device.Id != widget.Dashboard.DeviceId)
                return Result.Failure([UpdateWidgetErrors.OperationDashboardConflict]);

            widget.Operation = operation;
        }

        var positionChangeResult = PositionToChange(widget, request.Position, dashboard);
        if (positionChangeResult.IsFailure)
            return positionChangeResult;

        var result = await WidgetAttrToChange(widget, request, request);

        if (result.IsFailure)
            return result;

        var saveResult = await repository.UpdateWidget(widget, cancellationToken);

        if (saveResult.IsFailure)
            return Result.Failure(result.Errors);

        return Result.Success();
    }

    private static Result PositionToChange(Widget widget, WidgetPosition position, Dashboard dashboard)
    {
        if (!(dashboard.Layout.Columns >= position.X + position.Width))
            return Result.Failure([UpdateWidgetErrors.WidgetNotFitDashboard]);

        if (widget.Position.X == position.X && widget.Position.Y == position.Y &&
            widget.Position.Width == position.Width && widget.Position.Height == position.Height)
            return Result.Success();

        var widgetXEnd = widget.Position.X + widget.Position.Width - 1;
        var widgetYEnd = widget.Position.Y + widget.Position.Height - 1;

        foreach (var anotherWidget in dashboard.Widgets)
        {
            if (anotherWidget.Id == widget.Id)
                continue;

            if (WidgetsCollides(anotherWidget, widget.Position.X, widget.Position.Y, widgetXEnd, widgetYEnd))
                return Result.Failure([UpdateWidgetErrors.WidgetNotFitDashboard]);
        }

        widget.Position = position;
        return Result.Success();
    }

    private Result NameToChange(Widget widget, Dashboard dashboard, UpdateWidgetCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(command.Name))
            return Result.Success();

        if (widget.Layout.Name == command.Name)
            return Result.Success();

        var widgetExists = dashboard.Widgets.FirstOrDefault(x => x.Layout.Name == command.Name);

        if (widgetExists != null)
            return Result<Widget>.Failure([UpdateWidgetErrors.NameAlreadyUsed]);

        widget.Layout.Name = command.Name;
        return Result.Success();
    }

    private async Task<Result<Widget>> WidgetAttrToChange(Widget widget, UpdateWidgetCommand command, UpdateWidgetCommand request)
    {
        if (!string.IsNullOrEmpty(command.Icon))
            widget.Layout.Icon = command.Icon;

        if (!string.IsNullOrEmpty(command.WidgetConfiguration))
        {
            var configurationValidation = await widgetConfigurationValidator.Validate(widget.Type, request.WidgetConfiguration, widget.Operation.OperationType);

            if (!configurationValidation.IsSuccess)
                return Result<Widget>.Failure(configurationValidation.Errors);

            widget.WidgetConfiguration = command.WidgetConfiguration;
        }

        return Result<Widget>.Success(widget);
    }

    private static bool WidgetsCollides(Widget anotherWidget, int widgetX, int widgetY, int widgetXEnd, int widgetYEnd)
    {
        if (Between(anotherWidget.Position.X, widgetX, widgetXEnd))
            return true;

        if (Between(anotherWidget.Position.X + anotherWidget.Position.Width - 1, widgetX, widgetXEnd))
            return true;

        if (Between(anotherWidget.Position.Y, widgetY, widgetYEnd))
            return true;

        if (Between(anotherWidget.Position.Y + anotherWidget.Position.Height - 1, widgetY, widgetYEnd))
            return true;

        return false;
    }

    private static bool Between(int num, int start, int end)
    {
        return start <= num && num <= end;
    }
}