

using Senswave.Abstractions.Commands;

namespace Senswave.Devices.Application.Dashboards.Features.PatchDashboard;

public class PatchDashboardCommand: ICommand
{
    public Guid DashboardId { get; set; } = Guid.Empty;
    
    public Guid OwnerId { get; set; } = Guid.Empty;
    public Guid DeviceId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;
    
    public int Columns { get; set; }
}