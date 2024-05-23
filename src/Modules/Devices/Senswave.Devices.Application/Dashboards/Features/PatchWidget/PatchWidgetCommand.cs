
using Senswave.Abstractions.Commands;
using Senswave.Devices.Domain.Dashboards.ValueObjects;
using Senswave.Devices.Domain.Enums;

namespace Senswave.Devices.Application.Dashboards.Features.PatchWidget;

public class PatchWidgetCommand: ICommand
{
    public Guid WidgetId { get; set; } = Guid.Empty;
    public Guid OwnerId { get; set; } = Guid.Empty;
    
    public Guid OperationId { get; set; } = Guid.Empty;
    public Guid DashboardId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public WidgetType? WidgetType { get; set; }
    public string WidgetConfiguration { get; set; } = string.Empty;
    
    public WidgetPosition Position { get; set; }
}