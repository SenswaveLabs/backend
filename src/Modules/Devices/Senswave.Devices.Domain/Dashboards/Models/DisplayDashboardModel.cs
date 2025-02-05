using Senswave.Devices.Domain.Dashboards.Enums;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Dashboards.Models;

public class DisplayDashboardModel
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public DashboardType Type { get; set; }

    public JsonObject Configuration { get; set; }
}
