using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Dashboards.Services;

namespace Senswave.Devices.Application.Dashboards.Features.PatchDashboard;

public class PatchDashboardHandler(
    IDashboardAccessService accessService,
    IDashboardsQueryRespository dashboardsQueryRespository,
    IDashboardCommandRepository commandRepository) : ICommandHandler<PatchDashboardCommand>
{
    public async Task<Result> Handle(PatchDashboardCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManage(request.UserId, request.DashboardId, cancellationToken);

        if (!canManage)
            return Result.Failure(canManage.Errors);

        var dashboard = await commandRepository.GetDashboard(request.DashboardId, cancellationToken);

        if (dashboard is null)
            return Result.Failure(PatchDashboardErrors.DashboardNotFound);

        var nameChangeStatus = await NameToChange(dashboard, request, cancellationToken);

        if (nameChangeStatus.IsFailure)
            return nameChangeStatus;
        
        if (!string.IsNullOrEmpty(request.Icon))
            dashboard.Bar.Icon = request.Icon;

        var result = await commandRepository.UpdateDashboard(dashboard, cancellationToken);

        if (result.IsFailure)
            return Result.Failure(result.Errors);

        return Result.Success();
    }
    
    private async Task<Result> NameToChange(Dashboard dashboard, PatchDashboardCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(command.Name))
            return Result.Success();

        if (dashboard.Bar.Name == command.Name)
            return Result.Success();
        
        var dashboardExists = await dashboardsQueryRespository
            .NameIsUsed(dashboard.DeviceId, command.Name, cancellationToken);

        if (dashboardExists)
            return Result.Failure(PatchDashboardErrors.DashboardNameHasAlreadyExists);

        dashboard.Bar.Name = command.Name;
        return Result.Success();
    }
}