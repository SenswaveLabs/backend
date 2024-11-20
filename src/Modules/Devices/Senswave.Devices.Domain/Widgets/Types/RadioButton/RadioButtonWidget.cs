using Senswave.Devices.Domain.Operations.Enums;
using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Widgets.Types.RadioButton;

public class RadioButtonWidget : BaseWidget
{
    [JsonPropertyName("options")]
    public List<RadioButtonOption> Options { get; set; } = [];

    public override string AssembleValue(string value, string currentValue)
    {
        var option = Options.FirstOrDefault(x => x.Name == value);

        return option == null ? throw new ArgumentException("Couldn't match value") : option.Value;
    }

    protected override List<OperationType> AllowedOperationTypes() => 
    [
        OperationType.NumberValue,
        OperationType.IntegerValue,
        OperationType.TextValue,
    ];
}