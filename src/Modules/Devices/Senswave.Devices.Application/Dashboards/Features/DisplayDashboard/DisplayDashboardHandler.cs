using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Dashboards.Services;

namespace Senswave.Devices.Application.Dashboards.Features.DisplayDashboard;

internal class DisplayDashboardHandler(
    IDashboardAccessService accessService,
    IDashboardsQueryRespository repository) : IQueryHandler<DisplayDashboardQuery, Dashboard>
{
    public async Task<Result<Dashboard>> Handle(DisplayDashboardQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.DashboardId, cancellationToken);

        if (!canDisplay)
            return Result<Dashboard>.Failure(canDisplay.Errors);

        var dashboard = await repository.GetDashboard(request.DashboardId, cancellationToken);

        if (dashboard is null)
            return Result<Dashboard>.Failure(DisplayDashboardErrors.DashboardNotFound);

        return Result<Dashboard>.Success(dashboard);
    }
}
