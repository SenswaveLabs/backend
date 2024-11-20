namespace Senswave.Devices.Application.Devices.Features.TileAction;

internal class WidgetActionErrors
{
    public static Error WidgetNotFound => Error.NotFound("WidgetNotFound");
    public static Error WidgetHasNoOperation => Error.NotFound("WidgetHasNoOperation");
}
