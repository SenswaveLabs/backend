using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Widgets.Types.RadioButton;

public class RadioButtonWidget : BaseWidget
{
    protected override List<OperationType> AllowedOperationTypes() =>
    [
        OperationType.NumberValue,
        OperationType.IntegerValue,
        OperationType.TextValue,
    ];

    [JsonPropertyName("options")]
    public List<RadioButtonOption> Options { get; set; } = [];

    public override string AssembleValue(string value, string currentValue)
    {
        var option = Options.FirstOrDefault(x => x.Name == value);

        return option == null ? throw new ArgumentException("Couldn't match value") : option.Value;
    }

    public override JsonObject ToDisplay(Operation operation)
    {
        //var optionsArray = new JsonArray();

        //foreach(var option in Options)
        //{
        //    var optionJson = new JsonObject()
        //    {
        //        ["name"] = option.Name,
        //        ["icon"] = option.Icon,
        //        ["order"] = JsonValue.Create<int>(option.Order)
        //    };
        //    optionsArray.Add(optionJson);
        //}

        //var lastValue = operation.Values?
        //    .OrderByDescending(x => x.ProcessedAtUtc)
        //    .FirstOrDefault();

        //var currentOption = Options.FirstOrDefault(x => x.Value == lastValue?.Value);

        //if (currentOption is not null)
        //{
        //    return new()
        //    {
        //        ["options"] = optionsArray,
        //        ["current"] = new JsonObject()
        //        {
        //            ["name"] = currentOption.Name,
        //            ["icon"] = currentOption.Icon,
        //            ["order"] = JsonValue.Create<int>(currentOption.Order)
        //        }
        //    };
        //}

        return new()
        {
            //["options"] = optionsArray,
            ["current"] = null
        };
    }
}