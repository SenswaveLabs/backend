using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;

namespace Senswave.Devices.Application.Dashboards.Features.GetDashboards;

internal class GetDashboardsHandler(IDashboardsQueryRespository repository) : IQueryHandler<GetDashboardsQuery, IList<Dashboard>>
{
    public async Task<IResult<IList<Dashboard>>> Handle(GetDashboardsQuery request, CancellationToken cancellationToken)
    {
        var dashboards = await repository.GetDashboards(request.UserId, request.DeviceId, cancellationToken);

        if (dashboards.Count == 0)
            return Result<IList<Dashboard>>.Failure([GetDashboardsError.DashboardsNotFound]);
        
        return Result<IList<Dashboard>>.Success(dashboards);
    }
}
