namespace Senswave.Devices.Api.Dashboards.GetDashboard;

public class GetDashboardResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Icon { get; set; }

    public int Columns { get; set; }
    public int Rows { get; set; }
}
