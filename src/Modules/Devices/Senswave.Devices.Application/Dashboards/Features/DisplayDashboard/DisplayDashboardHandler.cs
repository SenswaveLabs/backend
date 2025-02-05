using Senswave.Devices.Domain.Dashboards.Factories;
using Senswave.Devices.Domain.Dashboards.Models;
using Senswave.Devices.Domain.Dashboards.Services;

namespace Senswave.Devices.Application.Dashboards.Features.DisplayDashboard;

internal sealed class DisplayDashboardHandler(
    DashboardFactory factory,
    IDashboardAccessService accessService) : IQueryHandler<DisplayDashboardQuery, DisplayDashboardModel>
{
    public async Task<Result<DisplayDashboardModel>> Handle(DisplayDashboardQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.DashboardId, cancellationToken);

        if (!canDisplay)
            return Result<DisplayDashboardModel>.Failure(canDisplay.Errors);

        var dashbaord = await factory.Create(request.DashboardId, cancellationToken);

        if (dashbaord.IsFailure)
            return Result<DisplayDashboardModel>.Failure(dashbaord.Errors);

        var response = await dashbaord.Data.ToDisplay(cancellationToken);

        if (response.IsFailure)
            return Result<DisplayDashboardModel>.Failure(response.Errors);

        return Result<DisplayDashboardModel>.Success(response.Data);
    }
}
