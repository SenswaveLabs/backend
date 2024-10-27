using Senswave.Devices.Api.Dashboards.Features.Shared;

namespace Senswave.Devices.Api.Dashboards.Features.GetWidget;

public class FullWidgetDto : WidgetDto
{
    public Guid DashboardId { get; set; }

    public string WidgetType { get; set; }

    public string WidgetConfiguration { get; set; }
}