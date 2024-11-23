using Senswave.Devices.Domain.Widgets.Models;

namespace Senswave.Devices.Api.Widgets.Features.DisplayWidgets;

public class DisplayWidgetListDto
{
    public List<WidgetDisplayModel> Items { get; set; } = [];
}
