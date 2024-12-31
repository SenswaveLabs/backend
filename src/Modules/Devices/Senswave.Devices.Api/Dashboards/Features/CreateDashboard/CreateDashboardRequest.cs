namespace Senswave.Devices.Api.Dashboards.Features.CreateDashboard;

public class CreateDashboardRequest
{
    public Guid DeviceId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public int Columns { get; set; }
    public int Rows { get; set; }
}