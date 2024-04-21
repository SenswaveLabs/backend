using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Widgets.ValueObjects;

namespace Senswave.Devices.Domain.Widgets.Entities;

public class Widget : AuditableEntity
{
    public Dashboard Dashboard { get; set; }

    public bool WidgetEnabled { get; set; }
    public WidgetType Type { get; set; }
    public string WidgetConfiguration { get; set; }

    public WidgetPosition Position { get; set; }
    public WidgetLayout Layout { get; set; }
    public Operation Operation { get; set; }
}
