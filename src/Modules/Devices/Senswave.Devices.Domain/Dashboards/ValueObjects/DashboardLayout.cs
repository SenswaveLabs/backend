using Senswave.Devices.Domain.Dashboards.Entities;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Devices.Domain.Dashboards.ValueObjects;

public class DashboardLayout
{
    public Dashboard Dashboard { get; set; }

    [Range(1, 10)]
    public int Rows { get; set; }
    [Range(1, 10)]
    public int Columns { get; set; }
}
