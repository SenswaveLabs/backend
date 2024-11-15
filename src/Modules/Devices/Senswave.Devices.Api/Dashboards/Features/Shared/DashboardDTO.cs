using Senswave.Devices.Api.Widgets.Features.Shared;

namespace Senswave.Devices.Api.Dashboards.Features.Shared;

public class DashboardDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Icon { get; set; }

    public int Columns { get; set; }
    public int Rows { get; set; }

    public List<WidgetDto> Widgets { get; set; }
}
