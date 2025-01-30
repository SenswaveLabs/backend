using System.Text.Json.Nodes;

namespace Senswave.Devices.Api.Dashboards.GetDashboard;

public class GetDashboardResponse
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string Icon { get; set; }

    public string Type { get; set; }

    public JsonObject Configuration { get; set; }
}
