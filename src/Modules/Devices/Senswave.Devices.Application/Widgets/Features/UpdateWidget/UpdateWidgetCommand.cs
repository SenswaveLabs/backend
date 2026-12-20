using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Widgets.Features.UpdateWidget;

/// <summary>
/// Changes a widget. A property left as <c>null</c> keeps its current value.
/// The type and the operation of a widget cannot change.
/// </summary>
public class UpdateWidgetCommand : ICommand
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid WidgetId { get; set; } = Guid.Empty;

    public string? Name { get; set; }

    public bool? Enabled { get; set; }

    /// <summary>
    /// Replaces the whole configuration of the widget.
    /// </summary>
    public JsonObject? Configuration { get; set; }
}
