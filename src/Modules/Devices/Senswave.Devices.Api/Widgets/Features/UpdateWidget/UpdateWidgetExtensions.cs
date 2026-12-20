using Senswave.Devices.Application.Widgets.Features.UpdateWidget;

namespace Senswave.Devices.Api.Widgets.Features.UpdateWidget;

internal static class UpdateWidgetExtensions
{
    internal static UpdateWidgetCommand ToCommand(this UpdateWidgetRequest request, Guid userId, Guid widgetId) => new()
    {
        UserId = userId,
        WidgetId = widgetId,
        Name = request.Name,
        Enabled = request.Enabled,
        Configuration = request.Configuration
    };
}
