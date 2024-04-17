using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Domain.Dashboards.ValueObjects;

public class DashboardBarLayout
{
    public Dashboard Dashboard { get; set; }

    public string Name { get; set; }
    public string IconReference { get; set; }
}
