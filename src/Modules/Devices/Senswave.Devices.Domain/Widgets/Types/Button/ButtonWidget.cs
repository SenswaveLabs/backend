using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Domain.Widgets.Types.Button;

public class ButtonWidget : ValueWidget
{
    protected override List<OperationType> AllowedOperationTypes() => [
        OperationType.BooleanValue,
        OperationType.IntegerValue,
        OperationType.TextValue,
        OperationType.NumberValue
    ];
}
