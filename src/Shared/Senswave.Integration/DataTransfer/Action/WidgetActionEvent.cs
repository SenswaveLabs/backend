namespace Senswave.Integration.DataTransfer.Action;

public class WidgetActionEvent
{
    public Guid DeviceId { get; set; }
    public Guid WidgetId { get; set; }
    public string Value { get; set; }
}
