using Senswave.Devices.Domain.Dashboards.Enums;
using Senswave.Devices.Domain.Dashboards.ValueObjects;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Shared.Consts;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Devices.Domain.Dashboards.Entities;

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
