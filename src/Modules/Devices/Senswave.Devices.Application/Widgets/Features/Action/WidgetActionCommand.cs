using Senswave.Abstractions.Commands;
using Senswave.Devices.Domain.Widgets.Models;

namespace Senswave.Devices.Application.Widgets.Features.Action;

public class WidgetActionCommand : ICommand<DisplayWidgetModel>
{
    public Guid WidgetId { get; set; }
    public Guid UserId { get; set; }
    public string Value { get; set; } = string.Empty;
}
