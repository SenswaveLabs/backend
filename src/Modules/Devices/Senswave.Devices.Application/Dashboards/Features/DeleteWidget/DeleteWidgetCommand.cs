using Senswave.Abstractions.Commands;

namespace Senswave.Devices.Application.Dashboards.Features.DeleteWidget;

public class DeleteWidgetCommand: ICommand
{
    public Guid OwnerId { get; set; } = Guid.Empty;
    public Guid WidgetId { get; set; } = Guid.Empty;
}