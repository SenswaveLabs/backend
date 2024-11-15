using Senswave.Abstractions.Commands;
using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Application.Dashboards.Features.PostDashboard;

public class PostDashboardCommand: ICommand<Dashboard>
{
    public Guid OwnerId { get; set; } = Guid.Empty;
    
    public Guid DeviceId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;
    
    public int Columns { get; set; }

    public int Rows { get; set; }
}