using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Slider;

public class SliderWidget : BaseWidget
{
    protected override List<OperationType> AllowedOperationTypes() => [
        OperationType.IntegerValue,
        OperationType.NumberValue
    ];

    public override string AssembleValue(string value, string currentValue)
    {
        return value;
    }

    public override JsonObject ToDisplay(Operation operation)
    {
        //var lastValue = operation.Values
        //    .OrderByDescending(x => x.ProcessedAtUtc)
        //.FirstOrDefault();

        //if (operation.Type == OperationType.NumberValue)
        //{
        //    var internalConfig = JsonSerializer.Deserialize<NumberOperation>(operation.Configuration);

        //    var internalCurrent = internalConfig?.Minimal ?? 0;

        //    if (lastValue?.Value is not null)
        //    {
        //        var parsed = NumberOperation.ParseNumber(lastValue?.Value!, out double ttmp);

        //        if (parsed)
        //            internalCurrent = ttmp;
        //    }

        //    return new()
        //    {
        //        ["current"] = internalCurrent,
        //        ["min"] = internalConfig?.Minimal,
        //        ["max"] = internalConfig?.Maximal
        //    };
        //}

        //var config = JsonSerializer.Deserialize<IntegerOperation>(operation.Configuration)!;

        //var current = config.Minimal ?? 0;

        //if (lastValue?.Value is not null)
        //{
        //    var parsed = int.TryParse(lastValue?.Value!, out int tmp);

        //    if (parsed)
        //        current = tmp;
        //}

        return new()
        {
            //["current"] = current,
            //["min"] = config.Minimal,
            //["max"] = config.Maximal
        };
    }
}
