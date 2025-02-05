using Senswave.Abstractions.Commands;

namespace Senswave.Devices.Application.Widgets.Features.Action;

public class WidgetActionCommand : ICommand
{
    public Guid WidgetId { get; set; }
    public Guid UserId { get; set; }
    public string Value { get; set; } = string.Empty;
}
