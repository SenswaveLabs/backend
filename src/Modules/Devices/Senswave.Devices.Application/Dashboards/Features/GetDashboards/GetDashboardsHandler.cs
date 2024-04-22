using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Infrastructure;

namespace Senswave.Devices.Application.Dashboards.Features.GetDashboards;

internal class GetDashboardsHandler(DevicesContext context) : IQueryHandler<GetDashboardsQuery, List<Dashboard>>
{
    public async Task<IResult<List<Dashboard>>> Handle(GetDashboardsQuery request, CancellationToken cancellationToken)
    {
        var query = context.Dashboards
            .Where(x => x.Device.OwnerId == request.UserId && x.Device.Id == request.DeviceId)
            .AsNoTracking();

        var dashboards = await query.ToListAsync(cancellationToken);

        if (dashboards.Count == 0)
            return Result<List<Dashboard>>.Failure([GetDashboardsError.DashboardsNotFound]);
        
        return Result<List<Dashboard>>.Success(dashboards);
    }
}
