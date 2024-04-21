using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Domain.Dashboards.ValueObjects;

public class DashboardBar
{
    public Dashboard Dashboard { get; set; }

    public string Name { get; set; }
    public string IconReference { get; set; }
}
