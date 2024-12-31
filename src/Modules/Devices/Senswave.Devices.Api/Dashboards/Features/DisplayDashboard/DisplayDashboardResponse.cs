namespace Senswave.Devices.Api.Dashboards.Features.DisplayDashboard;

public class DisplayDashboardResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Icon { get; set; }

    public int Columns { get; set; }
    public int Rows { get; set; }
}
