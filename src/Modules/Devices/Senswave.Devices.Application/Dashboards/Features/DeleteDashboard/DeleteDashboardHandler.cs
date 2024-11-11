using Microsoft.AspNetCore.Http;
using Senswave.Devices.Domain.Dashboards.Repositories;
using IResult = Senswave.Abstractions.Resulting.IResult;

namespace Senswave.Devices.Application.Dashboards.Features.DeleteDashboard;

public class DeleteDashboardHandler(IDashboardsQueryRespository queryRespository,
                                    IDashboardCommandRepository commandRepository)
                                    : ICommandHandler<DeleteDashboardCommand>
{
    public async Task<IResult> Handle(DeleteDashboardCommand request, CancellationToken cancellationToken)
    {
        // Can not delete dashboard if it is not exist
        var dashboard = await queryRespository.GetFullDashboard(request.DashboardId, cancellationToken);

        if (dashboard == null || dashboard.OwnerId != request.OwnerId)
            return Result.Failure([DeleteDashboardErrors.DashboardNotFound]);
        
        // Delete dashboard and ALL his widget
        await commandRepository.DeleteDashboardWithWidgets(dashboard, cancellationToken);

        return Result.Success();
    }
}