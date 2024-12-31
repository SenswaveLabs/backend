using Senswave.Devices.Api.Widgets.Shared.Position;
using Senswave.Devices.Application.Widgets.Features.UpdateWidget;

namespace Senswave.Devices.Api.Widgets.Features.UpdateWidget;

internal static class UpdateWidgetExtensions
{
    public static UpdateWidgetCommand ToCommand(this UpdateWidgetRequest dto, Guid userId, Guid widgetId) => new()
    {
        WidgetId = widgetId,
        OwnerId = userId,
        OperationId = dto.OperationId,

        Name = dto.Name,
        Icon = dto.Icon,

        Position = dto.Position.ToWidgetPosition(),
        WidgetConfiguration = dto.WidgetConfiguration,
    };
}
