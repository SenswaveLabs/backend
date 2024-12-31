using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.ValueObjects;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Features.CreateWidget;

public class CreateWidgetHandler(
    IWidgetAccessService widgetAccessService,
    IWidgetCommandRepository repository,
    IWidgetConfigurationValidator widgetConfigurationValidator)
    : ICommandHandler<CreateWidgetCommand, Widget>
{
    public async Task<Result<Widget>> Handle(CreateWidgetCommand request, CancellationToken cancellationToken)
    {
        var canManage = await widgetAccessService.CanManageDashboard(request.OwnerId, request.DashboardId, cancellationToken);

        if (!canManage)
            return Result<Widget>.Failure(canManage.Errors);

        var dashboard = await repository.GetDashboard(request.DashboardId, cancellationToken);

        if (dashboard is null)
            return Result<Widget>.Failure(CreateWidgetErrors.DashboardNotFound);

        if (!WidgetFitToDashboard(request, dashboard))
        {
            return Result<Widget>.Failure(CreateWidgetErrors.WrongWidgetPosition);
        }

        var widgetExists = dashboard.Widgets.FirstOrDefault(x => x.Layout.Name == request.Name);

        if (widgetExists != null)
        {
            return Result<Widget>.Failure(CreateWidgetErrors.WidgetAlreadyExists);
        }

        var operation = await repository.GetOperationWithDevice(request.OperationId, cancellationToken);

        if (operation == null)
        {
            return Result<Widget>.Failure(CreateWidgetErrors.OperationNotFound);
        }

        if (operation.Device.Id != dashboard.Device.Id)
        {
            return Result<Widget>.Failure(CreateWidgetErrors.DashboardOperationConflict);
        }

        var configurationValidation = await widgetConfigurationValidator.Validate(request.WidgetType, request.WidgetConfiguration, operation.OperationType);

        if (!configurationValidation.IsSuccess)
        {
            return Result<Widget>.Failure(configurationValidation.Errors);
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

        var result = await repository.CreateWidget(widget, cancellationToken);

        if (!result.IsSuccess)
            return Result<Widget>.Failure(CreateWidgetErrors.FailedToSaveWidget, result.Errors);

        return Result<Widget>.Success(widget);
    }

    private static bool WidgetFitToDashboard(CreateWidgetCommand request, Dashboard dashboard)
        => dashboard.Layout.Columns >= request.Position.X + request.Position.Width;
}