using Senswave.Devices.Domain.Widgets.Models;

namespace Senswave.Devices.Application.Widgets.Features.GetWidgets;

public class DisplayWidgetsQuery : IQuery<List<DisplayWidgetModel>>
{
    public Guid DashboardId { get; set; }
    public Guid UserId { get; set; }
}
