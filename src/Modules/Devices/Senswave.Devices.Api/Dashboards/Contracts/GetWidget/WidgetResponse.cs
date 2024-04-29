using Senswave.Devices.Api.Dashboards.Contracts.Shared;

namespace Senswave.Devices.Api.Dashboards.Contracts.GetWidget;

public class WidgetResponse: WidgetDTO
{
    public Guid DashboardId { get; set; }
    
    public string WidgetType { get; set; }
    
    public string WidgetConfiguration { get; set; }
}