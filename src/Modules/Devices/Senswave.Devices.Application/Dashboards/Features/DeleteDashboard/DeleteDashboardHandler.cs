using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Dashboards.Services;

namespace Senswave.Devices.Application.Dashboards.Features.DeleteDashboard;

public class DeleteDashboardHandler(
    IDashboardAccessService accessService,
    IDashboardCommandRepository commandRepository) : ICommandHandler<DeleteDashboardCommand>
{
    public async Task<Result> Handle(DeleteDashboardCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManage(request.UserId, request.DashboardId, cancellationToken);

        if (!canManage)
            return Result<Dashboard>.Failure(canManage.Errors);

        return await commandRepository.DeleteDashboardWithWidgets(request.DashboardId, cancellationToken);
    }
}