using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Devices.Entities.Sharing;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;

namespace Senswave.Devices.Application.Dashboards.Features.GetDashboard;

internal class GetDashboardHandler(
    IDashboardsQueryRespository repository,
    ISharingService sharingService) 
    : IQueryHandler<GetDashboardQuery, Dashboard>
{
    public async Task<IResult<Dashboard>> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        var dashboard = await repository.GetFullDashboard(request.DashboardId, cancellationToken);

        if (dashboard == null || !await sharingService.CheckPrivilege(dashboard.DeviceId, 
                request.UserId, dashboard.OwnerId, DeviceSharingType.Get, cancellationToken))
            return Result<Dashboard>.Failure([GetDashboardErrors.DashboardNotFound]);
            
        return Result<Dashboard>.Success(dashboard);
    }
    
}
