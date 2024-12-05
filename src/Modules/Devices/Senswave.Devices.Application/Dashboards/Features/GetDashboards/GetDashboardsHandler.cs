using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Dashboards.Services;

namespace Senswave.Devices.Application.Dashboards.Features.GetDashboards;

internal class GetDashboardsHandler(
    IDashboardAccessService accessService,
    IDashboardsQueryRespository repository) : IQueryHandler<GetDashboardsQuery, IList<Dashboard>>
{
    public async Task<Result<IList<Dashboard>>> Handle(GetDashboardsQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplayDevice(request.UserId, request.DeviceId, cancellationToken);

        if (!canDisplay)
            return Result<IList<Dashboard>>.Failure(canDisplay.Errors);

        var dashboards = await repository.GetDashboards(request.DeviceId, cancellationToken);

        if (dashboards.Count == 0)
            return Result<IList<Dashboard>>.Failure(GetDashboardsError.DashboardsNotFound);
        
        return Result<IList<Dashboard>>.Success(dashboards);
    }
}
