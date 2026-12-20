namespace Senswave.Devices.Application.Widgets.Features.UpdateWidget;

public static class UpdateWidgetErrors
{
    public static Error WidgetNotFound
        => Error.NotFound("WidgetNotFound", "Widget not found.");

    public static Error WidgetNameAlreadyUsed
        => Error.Conflict("WidgetNameAlreadyUsed", "Widget with provided name has already exists for operation");

    public static Error FailedToUpdateWidget
        => Error.Conflict("FailedToUpdateWidget", "Failed to update widget.");
}
