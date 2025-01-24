using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Types.Boolean;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Switch;

public class SwitchWidget : BaseWidget
{
    protected override List<OperationType> AllowedOperationTypes() => [
        OperationType.BooleanValue
    ];

    public override string AssembleValue(string incomingValue, string currentValue)
    {
        //if (incomingValue == BooleanOperation.StringOn || incomingValue == BooleanOperation.StringOff)
        //    return incomingValue;

        //if (BooleanOperation.StringOn == currentValue)
        //    return BooleanOperation.StringOff;
        
        //return BooleanOperation.StringOn;

        return currentValue;
    }

    public override JsonObject ToDisplay(Operation operation)
    {
        var lastValue = operation.Values
            .OrderByDescending(x => x.ProcessedAtUtc)
            .FirstOrDefault();

        return new()
        {
            //TODO: FIx
            ["current"] = 1//lastValue?.Value ?? null
        };
    }
}