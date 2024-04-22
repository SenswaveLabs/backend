using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Infrastructure;

namespace Senswave.Devices.Application.Dashboards.Features.GetDashboard;

internal class GetDashboardHandler(DevicesContext context) : IQueryHandler<GetDashboardQuery, Dashboard>
{
    public async Task<IResult<Dashboard>> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        var query = context.Dashboards
            .Where(x => x.OwnerId == request.UserId && x.Id == request.DashboardId)
            .Include(x => x.Widgets)
            .ThenInclude(x => x.Operation)
            .ThenInclude(x => x.OperationValues)
            .AsNoTracking();

        var dashboard = await query.FirstOrDefaultAsync(cancellationToken);

        if (dashboard == null)
            return Result<Dashboard>.Failure([GetDashboardErrors.DashboardNotFound]);

        return Result<Dashboard>.Success(dashboard);
    }
}
