namespace Senswave.Devices.Application.Widgets.Features.UpdateWidget;

public static class UpdateWidgetErrors
{
    public static Error WidgetNotFound =>
        Error.NotFound("WidgetNotFound", "Widget with provided id not found in the database");

    public static Error DashboardNotFound =>
        Error.NotFound("DashboardNotFound", "Dashboard with provided id not found in the database");
    public static Error OperationNotFound =>
        Error.NotFound("OperationNotFound", "Operation with provided id not found in the database");
    public static Error NameAlreadyUsed =>
        Error.Conflict("NameAlreadyUsed", "Widget with provided name has already been created");

    public static Error OperationDashboardConflict => Error.Conflict("OperationDashboardConflict",
        "Widget operation and widget dashboard must have the same device");

    public static Error WidgetNotFitDashboard => Error.Conflict("WidgetNotFitDashboard",
        "Widget position collide with other widgets or is out of dashboard range");

    public static Error OperationTypeConflict => Error.Conflict("OperationTypeConflict");
}