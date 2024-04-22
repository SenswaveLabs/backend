namespace Senswave.Devices.Api.Dashboards.Contracts.GetDashboard;

public class WidgetDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Icon { get; set; }

    public bool IsEnabled { get; set; }

    public int Width { get; set; }
    public int Height { get; set; }

    public int X { get; set; }
    public int Y { get; set; }

    public OperationDTO Operation { get; set; }
}
