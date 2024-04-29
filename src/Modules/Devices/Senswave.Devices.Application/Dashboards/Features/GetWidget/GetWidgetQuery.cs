using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Application.Dashboards.Features.GetWidget;

public class GetWidgetQuery: IQuery<Widget>
{
    public Guid UserId { get; set; }
    public Guid WidgetId { get; set; }
}