using System.Text.Json;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.TileTypes.Base;
using Senswave.Devices.Domain.Operations.Types;
using Senswave.Devices.Domain.Operations.Types.Integer;
using Senswave.Devices.Domain.Operations.Types.Number;

namespace Senswave.Devices.Domain.Devices.TileTypes.Slider;

public sealed class SliderDeviceTile(
    DeviceTile tile, SliderDeviceTileConfiguration configuration, IOperation operation) : BaseDeviceTile(tile)
{
    private static readonly Error InvalidConfiguration = Error.Validation(
        "InvalidSliderTileConfiguration", "Slider requires a finite numeric range, a valid step and a unit of at most 5 characters.");
    private static readonly Error InvalidValue = Error.Validation(
        "InvalidSliderTileValue", "Choose a numeric value within the slider range and step.");

    private (double Min, double Max) Range => operation switch
    {
        NumberOperation number => (number.Configuration.Min, number.Configuration.Max),
        IntegerOperation integer => (integer.Configuration.Min, integer.Configuration.Max),
        _ => (double.NaN, double.NaN)
    };

    private bool IsConfigurationValid()
    {
        var (min, max) = Range;
        var span = max - min;
        var step = configuration.Step;
        // shortcut: native slider 5.0.1 allocates one entry per step; revisit this cap after upgrading it.
        return double.IsFinite(min) && double.IsFinite(max) && double.IsFinite(span) && span > 0 &&
            double.IsFinite(step) && step >= 0 && step <= span &&
            (step == 0 || span / step <= 10_000) &&
            (operation is not IntegerOperation || (step >= 1 && step == Math.Truncate(step))) &&
            configuration.Unit is { Length: <= 5 };
    }

    public override Task<Result> Validate() => Task.FromResult(
        IsConfigurationValid() ? Result.Success() : Result.Failure(InvalidConfiguration));

    public override async Task<Result<DeviceTileMessageModel>> Preprocess(JsonNode value)
    {
        if (!IsConfigurationValid() || value is not JsonValue scalar ||
            scalar.GetValueKind() != JsonValueKind.Number || !scalar.TryGetValue<double>(out var number) ||
            !double.IsFinite(number) || number < Range.Min || number > Range.Max)
            return Result<DeviceTileMessageModel>.Failure(InvalidValue);

        if (configuration.Step > 0 && number != Range.Max)
        {
            var steps = (number - Range.Min) / configuration.Step;
            if (Math.Abs(steps - Math.Round(steps)) > 0.000001)
                return Result<DeviceTileMessageModel>.Failure(InvalidValue);
        }

        if (operation is IntegerOperation && number != Math.Truncate(number))
            return Result<DeviceTileMessageModel>.Failure(InvalidValue);

        JsonValue normalized = operation is IntegerOperation ? JsonValue.Create((int)number)! : JsonValue.Create(number)!;
        var compliant = await operation.IsValueCompliant(normalized);
        if (compliant.IsFailure)
            return Result<DeviceTileMessageModel>.Failure(compliant.Errors);

        return Result<DeviceTileMessageModel>.Success(new()
        {
            OperationId = operation.Id,
            Value = normalized
        });
    }

    public override Result<DisplayDeviceTileModel> ToDisplay()
    {
        if (!IsConfigurationValid()) return Result<DisplayDeviceTileModel>.Failure(InvalidConfiguration);
        return Result<DisplayDeviceTileModel>.Success(new()
        {
            Type = Type,
            Value = _tile.SwitchOperation?.Values.OrderByDescending(x => x.ProcessedAtUtc).FirstOrDefault()?.Value,
            Configuration = new()
            {
                ["step"] = configuration.Step,
                ["unit"] = configuration.Unit,
                ["range"] = new JsonObject { ["min"] = Range.Min, ["max"] = Range.Max }
            }
        });
    }

    public override DeviceTile AsEntity()
    {
        _tile.Configuration = JsonSerializer.SerializeToNode(configuration)!.AsObject();
        return _tile;
    }
}
