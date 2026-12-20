using System.Text.Json.Nodes;

namespace Senswave.Devices.Api.Widgets.Features.UpdateWidget;

/// <summary>
/// Fields that are not sent stay unchanged. The type and the operation of a widget are not part
/// of this contract and cannot change.
/// </summary>
public class UpdateWidgetRequest
{
    public string? Name { get; set; }

    public bool? Enabled { get; set; }

    /// <summary>
    /// The whole configuration of the widget. It replaces the current one and is checked against
    /// the rules of the widget type.
    /// </summary>
    public JsonObject? Configuration { get; set; }
}
