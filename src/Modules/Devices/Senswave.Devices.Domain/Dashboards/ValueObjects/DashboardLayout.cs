using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Domain.Dashboards.ValueObjects;

public class DashboardLayout
{
    public Dashboard Dashboard { get; set; }

    public int Rows { get; set; }
    public int Columns { get; set; }
}
