using Senswave.Abstractions.Commands;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.ValueObjects;

namespace Senswave.Devices.Application.Widgets.Features.CreateWidget;

public class CreateWidgetCommand : ICommand<Widget>
{
    public Guid OwnerId { get; set; } = Guid.Empty;

    public Guid OperationId { get; set; } = Guid.Empty;
    public Guid DashboardId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public WidgetType WidgetType { get; set; } = WidgetType.Invalid;
    public string WidgetConfiguration { get; set; } = "{}";

    public WidgetPosition Position { get; set; }

}