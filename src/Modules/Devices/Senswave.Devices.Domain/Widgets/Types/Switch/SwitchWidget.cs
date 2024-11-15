using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Domain.Widgets.Types.Switch;

public class SwitchWidget : BaseWidget
{
    protected override List<OperationType> AllowedOperationTypes() => [
        OperationType.BooleanValue
    ];
}