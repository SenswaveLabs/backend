using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Dashboards.ValueObjects;
using Senswave.Devices.Domain.Devices.Repositories;

namespace Senswave.Devices.Application.Dashboards.Features.PostDashboard;

public class PostDashboardHandler(IDevicesQueryRepository devicesQueryRepository,
                                IDashboardsQueryRespository dashboardsQueryRespository,
                                IDashboardCommandRepository dashboardCommandRepository)
                                : ICommandHandler<PostDashboardCommand, Dashboard>
{
    public async Task<IResult<Dashboard>> Handle(PostDashboardCommand request, CancellationToken cancellationToken)
    {
        // Check if the user has got privileges to create dashboard to this device
        
        var device =
            await devicesQueryRepository.GetDevice(request.OwnerId, request.DeviceId, cancellationToken);

        if (device == null)
        {
            return Result<Dashboard>.Failure([PostDashboardErrors.DeviceNotFound]);
        }
        
        // Check if dashboard with provided device and name is not already created
        var dashboardExists = await 
            dashboardsQueryRespository.IsDashboardExists(request.OwnerId, request.DeviceId, request.Name,
                cancellationToken);

        if (dashboardExists)
        {
            return Result<Dashboard>.Failure([PostDashboardErrors.DashboardAlreadyCreated]); 
        }
        
        // Create Dashboard with provided data
        var dashboard = new Dashboard
        {
            OwnerId = request.OwnerId,

            Device = device,

            Bar = new DashboardBar
            {
                Icon = request.Icon,
                Name = request.Name
            },

            Layout = new DashboardLayout
            {
                Columns = request.Columns,
                Rows = 0
            },

            Widgets = new List<Widget>(),

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        await dashboardCommandRepository.SaveDashboard(dashboard, cancellationToken);

        return Result<Dashboard>.Success(dashboard);
    }
}