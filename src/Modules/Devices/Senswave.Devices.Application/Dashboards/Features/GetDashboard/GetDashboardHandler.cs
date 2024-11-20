using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Services;

namespace Senswave.Devices.Application.Dashboards.Features.GetDashboard;

internal class GetDashboardHandler(
    IDashboardsQueryRespository repository,
    ISharingService sharingService) 
    : IQueryHandler<GetDashboardQuery, Dashboard>
{
    public async Task<Result<Dashboard>> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        var dashboard = await repository.GetFullDashboard(request.DashboardId, cancellationToken);

        if (dashboard == null || !await sharingService.CheckPrivilege(dashboard.DeviceId, 
                request.UserId, dashboard.OwnerId, DeviceSharingType.Get, cancellationToken))
            return Result<Dashboard>.Failure([GetDashboardErrors.DashboardNotFound]);

        //TODO: Process widgets to return properconfiguration
            
        return Result<Dashboard>.Success(dashboard);
    }
    
}
