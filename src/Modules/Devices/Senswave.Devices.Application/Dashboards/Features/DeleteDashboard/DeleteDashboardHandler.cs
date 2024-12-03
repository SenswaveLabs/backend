using Microsoft.AspNetCore.Http;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Result = Senswave.Abstractions.Resulting.Result;

namespace Senswave.Devices.Application.Dashboards.Features.DeleteDashboard;

public class DeleteDashboardHandler(
    IDashboardsQueryRespository queryRespository,
    IDashboardCommandRepository commandRepository) : ICommandHandler<DeleteDashboardCommand>
{
    public async Task<Result> Handle(DeleteDashboardCommand request, CancellationToken cancellationToken)
    {
        var hasAccess = await queryRespository.UserHasAccessToDashboard(request.UserId, request.DashboardId, cancellationToken);

        if (!hasAccess)
            return Result.Failure([DeleteDashboardErrors.DashboardNotFound]);
        
        return await commandRepository.DeleteDashboardWithWidgets(request.DashboardId, cancellationToken);
    }
}