using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;

namespace Senswave.Devices.Application.Dashboards.Features.GetDashboard;

internal class GetDashboardHandler(IDashboardsQueryRespository repository) : IQueryHandler<GetDashboardQuery, Dashboard>
{
    public async Task<IResult<Dashboard>> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        var dashboard = await repository.GetFullDashboard(request.UserId, request.DashboardId, cancellationToken);

        if (dashboard == null)
            return Result<Dashboard>.Failure([GetDashboardErrors.DashboardNotFound]);

        return Result<Dashboard>.Success(dashboard);
    }
}
