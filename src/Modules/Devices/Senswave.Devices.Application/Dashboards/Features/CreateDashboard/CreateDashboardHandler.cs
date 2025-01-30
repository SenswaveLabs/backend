using Microsoft.Extensions.Options;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Factories;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Dashboards.Services;
using Senswave.Devices.Domain.Devices.Options;

namespace Senswave.Devices.Application.Dashboards.Features.CreatedDashboard;

public class CreateDashboardHandler(
    DashboardFactory factory,
    IDashboardAccessService accessService,
    IDashboardsQueryRespository queryRepository,
    IOptions<DevicesOptions> options,
    IDashboardCommandRepository commandRepository) : ICommandHandler<CreateDashboardCommand, Dashboard>
{
    public async Task<Result<Dashboard>> Handle(CreateDashboardCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManageDevice(request.UserId, request.DeviceId, cancellationToken);

        if (!canManage)
            return Result<Dashboard>.Failure(canManage.Errors);

        var dashboardExists = await queryRepository.NameIsUsed(request.DeviceId, request.Name, cancellationToken);

        if (dashboardExists)
            return Result<Dashboard>.Failure(CreateDashboardErrors.DashboardAlreadyCreated);

        //TODO: Redis lock for device

        var operationsCount = await queryRepository.CountDashboardsByDevice(request.DeviceId, cancellationToken);

        if (options.Value.Limits.DashboardsPerDevice <= operationsCount)
            return Result<Dashboard>.Failure(CreateDashboardErrors.DashboardsLimitReached);

        var initializationResult = await factory.Initialize(request.DeviceId, request.Name, request.Icon, request.Type, request.Configuration);

        if (initializationResult.IsFailure)
            return Result<Dashboard>.Failure(initializationResult.Errors);

        var dashboard = initializationResult.Data
            .ToDashboard();

        var result = await commandRepository.CreateDashboard(dashboard, cancellationToken);

        if (result.IsFailure)
            return Result<Dashboard>.Failure(result.Errors);

        return Result<Dashboard>.Success(dashboard);
    }
}