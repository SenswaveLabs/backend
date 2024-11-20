using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Types.Boolean;

namespace Senswave.Devices.Domain.Widgets.Types.Switch;

public class SwitchWidget : BaseWidget
{
    public override string AssembleValue(string incomingValue, string currentValue)
    {
        if (incomingValue == BooleanOperation.On || incomingValue == BooleanOperation.Off)
            return incomingValue;

        if (BooleanOperation.On == currentValue)
            return BooleanOperation.Off;
        
        return BooleanOperation.On;
    }

    protected override List<OperationType> AllowedOperationTypes() => [
        OperationType.BooleanValue
    ];
}