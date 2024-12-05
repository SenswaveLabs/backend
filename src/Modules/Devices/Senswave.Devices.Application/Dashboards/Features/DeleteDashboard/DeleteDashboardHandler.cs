using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Dashboards.Services;

namespace Senswave.Devices.Application.Dashboards.Features.DeleteDashboard;

public class DeleteDashboardHandler(
    IDashboardAccessService dashboardAccessService,
    IDashboardCommandRepository commandRepository) : ICommandHandler<DeleteDashboardCommand>
{
    public async Task<Result> Handle(DeleteDashboardCommand request, CancellationToken cancellationToken)
    {
        var isOwner = await dashboardAccessService.IsOwner(request.UserId, request.DashboardId, cancellationToken);

        if (!isOwner)
            return Result.Failure(DeleteDashboardErrors.NoAccess, isOwner.Errors);
        
        return await commandRepository.DeleteDashboardWithWidgets(request.DashboardId, cancellationToken);
    }
}