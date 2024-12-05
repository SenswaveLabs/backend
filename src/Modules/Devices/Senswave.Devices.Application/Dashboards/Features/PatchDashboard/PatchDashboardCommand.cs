using Senswave.Abstractions.Commands;

namespace Senswave.Devices.Application.Dashboards.Features.PatchDashboard;

public class PatchDashboardCommand : ICommand
{
    public Guid UserId { get; set; } = Guid.Empty;
    public Guid DashboardId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;
}