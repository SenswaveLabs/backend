using Senswave.Devices.Api.Widgets.Shared.Position;

namespace Senswave.Devices.Api.Widgets.Features.UpdateWidget;

public class UpdateWidgetRequest
{
    public Guid OperationId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public string WidgetConfiguration { get; set; } = "{}";

    public PositionDto Position { get; set; }
}