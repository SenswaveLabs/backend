using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.AbstractValueWidget;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Button;

public class ButtonWidget : ValueWidget
{
    protected override List<OperationType> AllowedOperationTypes() => [
        OperationType.BooleanValue,
        OperationType.IntegerValue,
        OperationType.TextValue,
        OperationType.NumberValue
    ];

    public override JsonObject ToDisplay(Operation operation) => [];
}
