namespace Senswave.Devices.Application.Widgets.Features.Action;

internal class WidgetActionErrors
{
    public static Error WidgetNotFound => Error.NotFound("WidgetNotFound");
    public static Error WidgetHasNoOperation => Error.NotFound("WidgetHasNoOperation");
}
