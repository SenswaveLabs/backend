using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.ValueObjects;
using Senswave.Shared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Devices.Domain.Widgets.Entities;

public class Widget : AuditableEntity
{
    public Guid DashboardId { get; set; }
    public Dashboard Dashboard { get; set; }

    public bool WidgetEnabled { get; set; }
    public WidgetType Type { get; set; }

    [MaxLength(EntitiesConst.Configuration.MaxLenght)]
    public string WidgetConfiguration { get; set; }

    public WidgetPosition Position { get; set; }
    public WidgetLayout Layout { get; set; }
    public Operation Operation { get; set; }
}
