using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Devices.Entities.Sharing;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Devices.Domain.Widgets.ValueObjects;

namespace Senswave.Devices.Application.Widgets.Features.PatchWidget;

public class PatchWidgetHandler(
    IWidgetQueryRepository queryRepository,
    IDashboardsQueryRespository dashboardsQueryRespository,
    IOperationQueryRepository operationQueryRepository,
    IWidgetCommandRepository commandRepository,
    IWidgetConfigurationValidator widgetConfigurationValidator,
    ISharingService sharingService)
    : ICommandHandler<PatchWidgetCommand>
{
    public async Task<IResult> Handle(PatchWidgetCommand request, CancellationToken cancellationToken)
    {
        // Check if the widget exists
        var widget = await queryRepository.GetWidgetTracked(request.WidgetId, cancellationToken);

        if (widget == null || !await sharingService.CheckPrivilege(widget.Dashboard.DeviceId,
                request.OwnerId, widget.Dashboard.OwnerId, DeviceSharingType.Manage, cancellationToken))
            return Result.Failure([PatchWidgetErrors.WidgetNotFound]);

        // Check if the dashboard exists
        var dashboard =
            await dashboardsQueryRespository.GetDashboardWithWidgetsTracked(request.DashboardId,
                cancellationToken);

        if (dashboard == null)
            return Result.Failure([PatchWidgetErrors.DashboardNotFound]);

        widget.Dashboard = dashboard;

        // Check if provided name is free to use (no widget is using it)
        var nameChangeResult = NameToChange(widget, request, dashboard.Widgets);
        if (nameChangeResult.IsFailure)
            return nameChangeResult;

        // Check if operation exists
        var operation =
            await operationQueryRepository.GetOperationWithDeviceTracked(request.OperationId,
                cancellationToken);

        if (operation == null)
            return Result.Failure([PatchWidgetErrors.OperationNotFound]);

        widget.Operation = operation;

        // Check if operation and dashboard has got the same device
        if (operation.Device.Id != dashboard.Device.Id)
            return Result.Failure([PatchWidgetErrors.OperationDashboardConflict]);

        // Check if new widget position can fit to dashboard and will not collide with different widgets
        var positionChangeResult = PositionToChange(widget, request.Position, dashboard);
        if (positionChangeResult.IsFailure)
            return positionChangeResult;

        // Change other attributes
        var result = await WidgetAttrToChange(widget, request, request, operation.OperationType);

        if (result.IsFailure)
            return result;

        // Save changes
        await commandRepository.UploadWidget(widget, cancellationToken);

        return Result.Success();
    }

    private static Result PositionToChange(Widget widget, WidgetPosition position, Dashboard dashboard)
    {
        if (!(dashboard.Layout.Columns >= position.X + position.Width))
            return Result.Failure([PatchWidgetErrors.WidgetNotFitDashboard]);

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
                return Result.Failure([PatchWidgetErrors.WidgetNotFitDashboard]);
        }

        // Everything ok. Change the value of widget
        widget.Position = position;
        return Result.Success();
    }

    private static IResult NameToChange(Widget widget, PatchWidgetCommand command, IList<Widget> widgets)
    {
        if (string.IsNullOrEmpty(command.Name))
            return Result.Success();

        if (widget.Layout.Name == command.Name)
            return Result.Success();

        var widgetExists = widgets.FirstOrDefault(x => x.Layout.Name == command.Name);

        if (widgetExists != null)
            return Result<Widget>.Failure([PatchWidgetErrors.NameAlreadyUsed]);

        widget.Layout.Name = command.Name;
        return Result.Success();
    }

    private async Task<Result<Widget>> WidgetAttrToChange(Widget widget, PatchWidgetCommand command, PatchWidgetCommand request, OperationType type)
    {
        if (!string.IsNullOrEmpty(command.Icon))
            widget.Layout.Icon = command.Icon;

        if (command.WidgetType != WidgetType.Empty && command.WidgetType != WidgetType.Invalid)
            widget.Type = command.WidgetType;

        if (!string.IsNullOrEmpty(command.WidgetConfiguration))
        {
            var configurationValidation = await widgetConfigurationValidator.Validate(widget.Type, request.WidgetConfiguration, type);

            if (!configurationValidation.IsSuccess)
            {
                return Result<Widget>.Failure([configurationValidation.Errors.First() as Error]);
            }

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