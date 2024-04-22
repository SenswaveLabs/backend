using Senswave.Devices.Api.Dashboards.Contracts.GetDashboard;

namespace Senswave.Devices.Api.Dashboards.Contracts.GetDashboards;

public class DashboardDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Icon { get; set; }

    public int Columns { get; set; }
    public int Rows { get; set; }

    public List<WidgetDTO> Widgets { get; set; }
}
