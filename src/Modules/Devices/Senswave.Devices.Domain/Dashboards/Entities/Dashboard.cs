using Senswave.Devices.Domain.Dashboards.Enums;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Shared.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Nodes;
namespace Senswave.Devices.Domain.Dashboards.Entities;

public class Dashboard : AuditableEntity
{
    public Guid DeviceId { get; set; }
    public Device Device { get; set; }

    [MaxLength(EntitiesConst.Icons.NameLength)]
    public string Icon { get; set; } = string.Empty;

    [Required]
    [MinLength(EntitiesConst.Names.MinLength)]
    [MaxLength(EntitiesConst.Names.MaxLength)]
    public string Name { get; set; } = string.Empty;

    public DashboardType Type { get; set; } = DashboardType.Grid;

    public JsonObject Configuration { get; set; } = [];
}
