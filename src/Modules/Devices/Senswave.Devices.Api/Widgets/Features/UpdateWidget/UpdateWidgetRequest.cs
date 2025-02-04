using System.Text.Json.Nodes;

namespace Senswave.Devices.Api.Widgets.Features.UpdateWidget;

public class UpdateWidgetRequest
{
    public Guid OperationId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public JsonObject Configuration { get; set; } = [];
}