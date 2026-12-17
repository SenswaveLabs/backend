using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.TileTypes.Base;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Types;
using Senswave.Devices.Domain.Operations.Types.Integer;
using Senswave.Devices.Domain.Operations.Types.Number;
using System.Text.Json;

namespace Senswave.Devices.Domain.Devices.TileTypes.Slider;

public sealed class SliderDeviceTile(
    DeviceTile tile,
    SliderDeviceTileConfiguration configuration,
    IOperation operation) : BaseDeviceTile(tile)
{
    internal static readonly Error InvalidConfiguration = Error.Validation(
        "InvalidSliderTileConfiguration", "Slider requires a finite numeric range, a valid step and a unit of at most 5 characters.");

    private static readonly Error InvalidValue = Error.Validation(
        "InvalidSliderTileValue", "Choose a numeric value within the slider range and step.");

    public SliderDeviceTileConfiguration Configuration => configuration;

    public IOperation Operation => operation;

    public bool IsInteger => operation is IntegerOperation;

    public double Min => Range.Min;

    public double Max => Range.Max;

    public override IReadOnlyCollection<Guid> OperationIds => [operation.Id];

    private (double Min, double Max) Range => operation switch
    {
        NumberOperation number => (number.Configuration.Min, number.Configuration.Max),
        IntegerOperation integer => (integer.Configuration.Min, integer.Configuration.Max),
        _ => (double.NaN, double.NaN)
    };

    private bool IsConfigurationValid() => new SliderDeviceTileValidator().Validate(this).IsValid;

    public override Task<Result> Validate()
    {
        if (operation.Type is not (OperationType.Number or OperationType.Integer))
            return Task.FromResult(Result.Failure(BaseDeviceTileErrors.InvalidTileOperationType));

        return Task.FromResult(IsConfigurationValid() ? Result.Success() : Result.Failure(InvalidConfiguration));
    }

    public override async Task<Result<DeviceTileMessageModel>> Preprocess(JsonNode value)
    {
        if (!IsConfigurationValid() || value is not JsonValue scalar ||
            scalar.GetValueKind() != JsonValueKind.Number || !scalar.TryGetValue<double>(out var number) ||
            !double.IsFinite(number) || number < Min || number > Max)
        {
            return Result<DeviceTileMessageModel>.Failure(InvalidValue);
        }

        if (configuration.Step > 0 && number != Max)
        {
            var steps = (number - Min) / configuration.Step;
            if (Math.Abs(steps - Math.Round(steps)) > 0.000001)
                return Result<DeviceTileMessageModel>.Failure(InvalidValue);
        }

        if (IsInteger && number != Math.Truncate(number))
            return Result<DeviceTileMessageModel>.Failure(InvalidValue);

        var normalized = IsInteger ? JsonValue.Create((int)number)! : JsonValue.Create(number)!;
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
        if (!IsConfigurationValid())
            return Result<DisplayDeviceTileModel>.Failure(InvalidConfiguration);

        return Result<DisplayDeviceTileModel>.Success(new()
        {
            Type = Type,
            Value = _tile.SwitchOperation?.Values.OrderByDescending(x => x.ProcessedAtUtc).FirstOrDefault()?.Value,
            Configuration = new()
            {
                ["step"] = configuration.Step,
                ["unit"] = configuration.Unit,
                ["range"] = new JsonObject { ["min"] = Min, ["max"] = Max }
            }
        });
    }

    public override DeviceTile AsEntity()
    {
        _tile.Configuration = JsonSerializer.SerializeToNode(configuration)!.AsObject();
        return _tile;
    }
}
