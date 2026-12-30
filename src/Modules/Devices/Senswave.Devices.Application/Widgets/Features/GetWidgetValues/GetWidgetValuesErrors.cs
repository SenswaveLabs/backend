namespace Senswave.Devices.Application.Widgets.Features.GetWidgetValues;

public static class GetWidgetValuesErrors
{
    public static Error WidgetNotFound => Error.NotFound("WidgetNotFound", "Widget not found.");

    public static Error WidgetTypeNotSupported => Error.Validation("WidgetTypeNotSupported", "Values are not available for this widget type.");
}
