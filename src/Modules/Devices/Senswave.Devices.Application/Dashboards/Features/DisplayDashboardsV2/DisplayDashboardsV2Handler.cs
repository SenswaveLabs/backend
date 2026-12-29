using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Dashboards.Services;

namespace Senswave.Devices.Application.Dashboards.Features.DisplayDashboardsV2;

internal sealed class DisplayDashboardsV2Handler(
    IDashboardAccessService accessService,
    IDashboardsQueryRespository repository) : IQueryHandler<DisplayDashboardsV2Query, List<Dashboard>>
{
    public async Task<Result<List<Dashboard>>> Handle(DisplayDashboardsV2Query request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplayDevice(request.UserId, request.DeviceId, cancellationToken);

        if (!canDisplay)
            return Result<List<Dashboard>>.Failure(canDisplay.Errors);

        var dashboards = await repository.GetDashboards(request.DeviceId, cancellationToken);

        return Result<List<Dashboard>>.Success(dashboards);
    }
}
