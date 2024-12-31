namespace Senswave.Devices.Application.Widgets.Features.CreateWidget;

public class CreateWidgetErrors
{
    public static Error DashboardNotFound =>
        Error.NotFound("DashboardNotFound", "Dashboard with provided id not found");

    public static Error OperationNotFound =>
        Error.NotFound("OperationNotFound", "Operation with provided id not found");

    public static Error WidgetAlreadyExists => Error.Conflict("WidgetAlreadyExists",
        "Widget with provided name has already exists in this dashboard");

    public static Error WrongWidgetPosition => Error.Validation("WrongWidgetPosition",
        "Widget can not fit to dashboard. Provided wrong positions of the widget");

    public static Error DashboardOperationConflict => Error.Conflict("DashboardOperationConflict",
        "Wrong Operation. The operation should run on the same device as the dashboard");

    public static Error FailedToSaveWidget => Error.Conflict("FailedToSaveWidget");
}