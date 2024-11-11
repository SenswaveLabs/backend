using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Devices.Entities.Sharing;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;

namespace Senswave.Devices.Application.Dashboards.Features.PatchDashboard;

public class PatchDashboardHandler(
    IDashboardsQueryRespository queryRespository,
    IDevicesQueryRepository devicesQueryRepository,
    IDashboardsQueryRespository dashboardsQueryRespository,
    IDashboardCommandRepository commandRepository,
    ISharingService sharingService)
    : ICommandHandler<PatchDashboardCommand>
{
    public async Task<IResult> Handle(PatchDashboardCommand request, CancellationToken cancellationToken)
    {
        // Check if the dashboard exists in the database
        var dashboard =
            await queryRespository.GetDashboardWithWidgets(request.DashboardId, cancellationToken);

        if (dashboard == null || ! await sharingService.CheckPrivilege(dashboard.DeviceId,
                request.OwnerId, dashboard.OwnerId, DeviceSharingType.Manage, cancellationToken))
            return Result.Failure([PatchDashboardErrors.DashboardNotFound]);
        
        /* Check if the user has got privileges to update dashboard on this device
            Also if User want to change dashboard.device the dashboard must have 0 widgets
            Otherwise it will occurs integration problems (dashboard with device d1 will have
            widgets from device d2)
        */
        var deviceChangedStatus = await DeviceToChange(dashboard, request, cancellationToken);
        if (deviceChangedStatus.IsFailure)
            return deviceChangedStatus;

        var nameChangeStatus = await NameToChange(dashboard, request, cancellationToken);
        if (nameChangeStatus.IsFailure)
            return nameChangeStatus;
        
        IconToChange(dashboard, request.Icon);
        
        /* Check if the widget layout may be changed
            For example if there is the widgets on the tiles (x,y) => (3,1)
            it is forbidden to shrink the width of the dashboard to columns = 2
            The function also pay attention on width of each tile
         */
        var columnChangeStatus = ColumnToChange(dashboard, request.Columns);
        if (columnChangeStatus.IsFailure)
            return columnChangeStatus;
        
        // Save all changes
        await commandRepository.UploadDashboard(dashboard, cancellationToken);
        return Result.Success();
    }
    
    private static Result ColumnToChange(Dashboard dashboard, int newColumns)
    {
        if (newColumns == 0)
            return Result.Success();
        
        foreach (var widget in dashboard.Widgets)
        {
            if (widget.Position.X + widget.Position.Width > newColumns)
                return Result.Failure([PatchDashboardErrors.DashboardBarError]);
        }

        dashboard.Layout.Columns = newColumns;
        return Result.Success();
    }
    
    private static void IconToChange(Dashboard dashboard, string newIcon)
    {
        if (!string.IsNullOrEmpty(newIcon))
            dashboard.Bar.Icon = newIcon;
    }
    
    private async Task<IResult> NameToChange(Dashboard dashboard, PatchDashboardCommand command,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(command.Name))
            return Result.Success();

        if (dashboard.Bar.Name == command.Name)
            return Result.Success();
        
        var dashboardExists = await 
            dashboardsQueryRespository.IsDashboardExists(command.DeviceId, command.Name,
                cancellationToken);
        
        // Dashboard with provided name has already exists in the system
        if (dashboardExists)
            return Result.Failure([PatchDashboardErrors.DashboardNameHasAlreadyExists]);

        dashboard.Bar.Name = command.Name;
        return Result.Success();
    }
    
    private async Task<IResult> DeviceToChange(Dashboard dashboard, PatchDashboardCommand command, CancellationToken cancellationToken)
    {
        if (dashboard.Device.Id == command.DeviceId)
            return Result.Success();
        
        if (command.DeviceId == Guid.Empty)
            return Result.Success();

        if (dashboard.Widgets.Count > 0)
            return Result.Failure([PatchDashboardErrors.DeviceWidgetConflict]);
        
        var device =
            await devicesQueryRepository.GetDevice(command.DeviceId, cancellationToken);

        // Provided deviceId is wrong because it is not exists in the system
        if (device == null)
            return Result.Failure([PatchDashboardErrors.DeviceNotFound]);
        
        dashboard.Device = device;

        return Result.Success();
    }
}