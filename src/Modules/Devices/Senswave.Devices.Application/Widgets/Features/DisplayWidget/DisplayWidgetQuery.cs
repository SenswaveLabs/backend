using Senswave.Devices.Domain.Widgets.Models;

namespace Senswave.Devices.Application.Widgets.Features.DisplayWidget;

public class DisplayWidgetQuery : IQuery<DisplayWidgetModel>
{
    public Guid UserId { get; set; }
    public Guid WidgetId { get; set; }
}
