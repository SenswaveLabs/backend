using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Services;

namespace Senswave.Devices.Application.Dashboards.Features.GetDashboards;

internal class GetDashboardsHandler(
    IDashboardsQueryRespository repository,
    IDevicesQueryRepository devicesQueryRepository,
    ISharingService sharingService)
    : IQueryHandler<GetDashboardsQuery, IList<Dashboard>>
{
    public async Task<Result<IList<Dashboard>>> Handle(GetDashboardsQuery request, CancellationToken cancellationToken)
    {

        var device = await devicesQueryRepository.GetDevice(request.DeviceId, cancellationToken);

        if (device is null || !await sharingService.CheckPrivilege(request.DeviceId, request.UserId,
                device.OwnerId, DeviceSharingType.Get, cancellationToken))
        {
            return Result<IList<Dashboard>>.Failure([GetDashboardsError.DashboardsNotFound]);
        }

        var dashboards = await repository.GetDashboards(request.DeviceId, cancellationToken);

        if (dashboards.Count == 0)
            return Result<IList<Dashboard>>.Failure([GetDashboardsError.DashboardsNotFound]);
        
        return Result<IList<Dashboard>>.Success(dashboards);
    }
}
