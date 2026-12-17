namespace Senswave.Devices.Domain.Widgets.Models;

/// <summary>
/// What was deleted or changed together with a widget.
/// </summary>
public class DeletedWidgetModel
{
    public Guid DeviceId { get; set; } = Guid.Empty;

    public Guid WidgetId { get; set; } = Guid.Empty;

    public List<Guid> ChangedDashboardIds { get; set; } = [];
}
