namespace Senswave.Devices.Api.Dashboards.Features.Shared;

public class WidgetDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Icon { get; set; }

    public string WidgetType { get; set; }

    public bool IsEnabled { get; set; }

    public int Width { get; set; }
    public int Height { get; set; }

    public int X { get; set; }
    public int Y { get; set; }

    public OperationDTO Operation { get; set; }
}
