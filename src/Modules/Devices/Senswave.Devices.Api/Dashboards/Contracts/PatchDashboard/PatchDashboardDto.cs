namespace Senswave.Devices.Api.Dashboards.Contracts.PatchDashboard;

public class PatchDashboardDto
{
    public Guid DeviceId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;
    
    public int Columns { get; set; }
}