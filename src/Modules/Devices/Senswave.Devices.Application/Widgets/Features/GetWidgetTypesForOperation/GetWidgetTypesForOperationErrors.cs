namespace Senswave.Devices.Application.Widgets.Features.GetWidgetTypesForOperation;

public class GetWidgetTypesForOperationErrors
{
    public static Error OperationNotFound =>
        Error.NotFound("OperationNotFound", "Operation with provided id not found");
}
