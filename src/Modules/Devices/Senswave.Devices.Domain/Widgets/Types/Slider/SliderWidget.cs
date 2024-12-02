using Senswave.Abstractions.Entities;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Types.Integer;
using Senswave.Devices.Domain.Operations.Types.Number;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Slider;

public class SliderWidget : BaseWidget
{
    public bool IsOperationTypeSupported(OperationType operationType)
        => AllowedOperationTypes().Contains(operationType);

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
        var lastValue = operation.OperationValues
            .OrderByDescending(x => x.ProcessedAtUtc)
        .FirstOrDefault();

        if (operation.OperationType == OperationType.NumberValue)
        {
            var internalConfig = JsonSerializer.Deserialize<NumberOperation>(operation.OperationConfiguration);

            var internalCurrent = internalConfig.Minimal ?? 0;

            if (lastValue?.Value is not null)
            {
                var parsed = NumberOperation.ParseNumber(lastValue?.Value!, out double ttmp);

                if (parsed)
                    internalCurrent = ttmp;
            }

            return new()
            {
                ["current"] = internalCurrent,
                ["min"] = internalConfig.Minimal,
                ["max"] = internalConfig.Maximal
            };
        }

        var config = JsonSerializer.Deserialize<IntegerOperation>(operation.OperationConfiguration)!;

        var current = config.Minimal ?? 0;

        if (lastValue?.Value is not null)
        {
            var parsed = int.TryParse(lastValue?.Value!, out int tmp);

            if (parsed)
                current = tmp;
        }

        return new()
        {
            ["current"] = current,
            ["min"] = config.Minimal,
            ["max"] = config.Maximal
        };
    }
}
