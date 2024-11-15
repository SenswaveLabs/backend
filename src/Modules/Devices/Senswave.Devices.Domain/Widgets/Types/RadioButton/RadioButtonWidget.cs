using Senswave.Devices.Domain.Operations.Enums;
using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Widgets.Types.RadioButton;

public class RadioButtonWidget : BaseWidget
{
    [JsonPropertyName("options")]
    public List<RadioButtonOption> Options { get; set; } = [];

    protected override List<OperationType> AllowedOperationTypes() => 
    [
        OperationType.NumberValue,
        OperationType.IntegerValue,
        OperationType.TextValue,
    ];
}