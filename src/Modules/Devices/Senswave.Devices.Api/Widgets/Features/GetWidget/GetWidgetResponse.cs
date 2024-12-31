namespace Senswave.Devices.Api.Widgets.Features.GetWidget;

public class GetWidgetResponse
{
    public Guid Id { get; set; }
    public Guid DashboardId { get; set; }
    public string Name { get; set; }
    public string Icon { get; set; }

    public string WidgetType { get; set; }

    public bool IsEnabled { get; set; }

    public int Width { get; set; }
    public int Height { get; set; }

    public int X { get; set; }
    public int Y { get; set; }

    public string WidgetConfiguration { get; set; }

    public OperationDto Operation { get; set; }
}