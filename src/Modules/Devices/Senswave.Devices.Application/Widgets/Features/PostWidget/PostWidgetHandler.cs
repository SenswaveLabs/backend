using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.ValueObjects;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Services;

namespace Senswave.Devices.Application.Widgets.Features.PostWidget;

public class PostWidgetHandler(
    IDashboardsQueryRespository dashboardsQueryRespository,
    IOperationQueryRepository operationQueryRepository,
    IWidgetCommandRepository commandRepository,
    IWidgetConfigurationValidator widgetConfigurationValidator,
    ISharingService sharingService)
    : ICommandHandler<PostWidgetCommand, Widget>
{
    public async Task<Result<Widget>> Handle(PostWidgetCommand request, CancellationToken cancellationToken)
    {
        // Check if the dashboard exists
        var dashboard = await dashboardsQueryRespository
            .GetDashboardWithWidgetsTracked(request.DashboardId, cancellationToken);

        if (dashboard == null || !await sharingService.CheckPrivilege(dashboard.DeviceId,
                request.OwnerId, dashboard.OwnerId, DeviceSharingType.Manage, cancellationToken))
            return Result<Widget>.Failure([PostWidgetErrors.DashboardNotFound]);

        // Check if the widget may fit to dashboard
        if (!WidgetFitToDashboard(request, dashboard))
        {
            return Result<Widget>.Failure([PostWidgetErrors.WrongWidgetPosition]);
        }

        // Check if the widget has not already been created
        var widgetExists = dashboard.Widgets.FirstOrDefault(x => x.Layout.Name == request.Name);

        if (widgetExists != null)
        {
            return Result<Widget>.Failure([PostWidgetErrors.WidgetAlreadyExists]);
        }

        // Get the operation
        var operation = await operationQueryRepository.GetOperationWithDeviceTracked(request.OperationId, cancellationToken);

        if (operation == null)
        {
            return Result<Widget>.Failure([PostWidgetErrors.OperationNotFound]);
        }

        // Check if the operation has got the same device as dashboard
        if (operation.Device.Id != dashboard.Device.Id)
        {
            return Result<Widget>.Failure([PostWidgetErrors.DashboardOperationConflict]);
        }

        // Create the widget and save it to database

        var configurationValidation = await widgetConfigurationValidator.Validate(request.WidgetType, request.WidgetConfiguration, operation.OperationType);

        if (!configurationValidation.IsSuccess)
        {
            //TODO: Remove iresult
            return Result<Widget>.Failure([configurationValidation.Errors.First() as Error]);
        }

        var widget = new Widget
        {
            Dashboard = dashboard,
            Operation = operation,

            WidgetEnabled = true,

            Type = request.WidgetType,
            WidgetConfiguration = configurationValidation.Data,

            Position = request.Position,
            Layout = new WidgetLayout
            {
                Icon = request.Icon,
                Name = request.Name
            },

            UpdatedAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow
        };

        await commandRepository.SaveWidget(widget, cancellationToken);

        return Result<Widget>.Success(widget);
    }

    private static bool WidgetFitToDashboard(PostWidgetCommand request, Dashboard dashboard)
        => dashboard.Layout.Columns >= request.Position.X + request.Position.Width;
}