namespace Senswave.Devices.Application.Widgets.Features.DeleteWidget;

public static class DeleteWidgetErrors
{
    public static Error WidgetNotFound =>
        Error.NotFound("WidgetNotFound", "Widget with provided id does not exists in the database");
}