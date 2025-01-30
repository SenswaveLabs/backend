using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Shared.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Entities;

public class Widget : AuditableEntity
{
    public Guid OperationId { get; set; }
    public Operation Operation { get; set; }

    [Required]
    [MinLength(EntitiesConst.Names.MinLength)]
    [MaxLength(EntitiesConst.Names.MaxLength)]
    public string Name { get; set; } = string.Empty;

    public bool Enabled { get; set; }
    public WidgetType Type { get; set; }

    public JsonObject Configuration { get; set; } = [];
}
