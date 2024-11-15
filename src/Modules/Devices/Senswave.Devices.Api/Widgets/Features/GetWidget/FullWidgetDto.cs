using Senswave.Devices.Api.Widgets.Features.Shared;

namespace Senswave.Devices.Api.Widgets.Features.GetWidget;

public class FullWidgetDto : WidgetDto
{
    public Guid DashboardId { get; set; }

    public string WidgetConfiguration { get; set; }
}