using Senswave.Devices.Api.Dashboards.Features.Shared;
using Senswave.Devices.Domain.Dashboards.ValueObjects;

namespace Senswave.Devices.Api.Widgets.Features.PostWidget;

public class CreateWidgetRequest
{
    public Guid OperationId { get; set; } = Guid.Empty;
    public Guid DashboardId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public string WidgetType { get; set; } = string.Empty;
    public string WidgetConfiguration { get; set; } = "{}";

    public PositionDto Position { get; set; }

}