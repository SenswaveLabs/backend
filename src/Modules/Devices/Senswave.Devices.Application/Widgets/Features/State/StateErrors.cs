namespace Senswave.Devices.Application.Widgets.Features.State;

internal sealed class StateErrors
{
    internal static Error WidgetNotFound = Error.NotFound("WidgetNotFound", "Widget not found.");

    internal static Error FailedToUpdateWidget = Error.Failure("FailedToUpdateWidget", "Failed to update widget state.");
}
