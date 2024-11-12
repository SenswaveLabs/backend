using Senswave.Abstractions.Commands;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Enums;
using Senswave.Devices.Domain.Dashboards.ValueObjects;

namespace Senswave.Devices.Application.Dashboards.Features.PostWidget;

public class PostWidgetCommand: ICommand<Widget>
{
    public Guid OwnerId { get; set; } = Guid.Empty;
    
    public Guid OperationId { get; set; } = Guid.Empty;
    public Guid DashboardId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public WidgetType? WidgetType { get; set; }
    public string WidgetConfiguration { get; set; } = "{}";
    
    public WidgetPosition Position { get; set; }
    
}