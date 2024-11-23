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
        if (incomingValue == BooleanOperation.On || incomingValue == BooleanOperation.Off)
            return incomingValue;

        if (BooleanOperation.On == currentValue)
            return BooleanOperation.Off;
        
        return BooleanOperation.On;
    }

    public override JsonObject ToDisplay(Operation operation)
    {
        var lastValue = operation.OperationValues
            .OrderByDescending(x => x.ProcessedAtUtc)
            .FirstOrDefault();

        return new()
        {
            ["current"] = lastValue?.Value ?? null
        };
    }
}