using Senswave.Abstractions.Commands;
using Senswave.Devices.Domain.Widgets.ValueObjects;

namespace Senswave.Devices.Application.Widgets.Features.UpdateWidget;

public class UpdateWidgetCommand : ICommand
{
    public Guid WidgetId { get; set; } = Guid.Empty;
    public Guid OwnerId { get; set; } = Guid.Empty;

    public Guid OperationId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public string WidgetConfiguration { get; set; } = "{}";

    public WidgetPosition Position { get; set; }
}