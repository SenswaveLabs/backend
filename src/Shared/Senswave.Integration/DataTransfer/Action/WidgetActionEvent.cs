namespace Senswave.Integration.DataTransfer.Action;

public class WidgetActionEvent
{
    public Guid DeviceId { get; set; }
    public List<Guid> WidgetIds { get; set; } = [];
}
