using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.TileTypes.Base;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Types;
using Senswave.Devices.Domain.Operations.Types.Option;
using System.Text.Json;

namespace Senswave.Devices.Domain.Devices.TileTypes.Options;

public sealed class OptionsDeviceTile(
    DeviceTile tile,
    OptionsDeviceTileConfiguration configuration,
    IOperation operation) : BaseDeviceTile(tile)
{
    internal static readonly Error InvalidConfiguration = Error.Validation(
        "InvalidOptionsTileConfiguration", "Options tile requires an options operation with unique named choices.");

    private static readonly Error InvalidValue = Error.Validation(
        "InvalidOptionsTileValue", "Choose an available option name.");

    public OptionsDeviceTileConfiguration Configuration => configuration;

    public override IReadOnlyCollection<Guid> OperationIds => [operation.Id];

    public List<string> Choices => operation is OptionOperation options
        ? options.Configuration.Options?.Select(x => x.Name).ToList() ?? []
        : [];

    private bool IsConfigurationValid() => new OptionsDeviceTileValidator().Validate(this).IsValid;

    public override Task<Result> Validate()
    {
        if (operation.Type != OperationType.Options)
            return Task.FromResult(Result.Failure(BaseDeviceTileErrors.InvalidTileOperationType));

        return Task.FromResult(IsConfigurationValid() ? Result.Success() : Result.Failure(InvalidConfiguration));
    }

    public override async Task<Result<DeviceTileMessageModel>> Preprocess(JsonNode value)
    {
        if (!IsConfigurationValid() || value is not JsonValue scalar || scalar.GetValueKind() != JsonValueKind.String)
            return Result<DeviceTileMessageModel>.Failure(InvalidValue);

        var compliant = await operation.IsValueCompliant(scalar);
        if (compliant.IsFailure)
            return Result<DeviceTileMessageModel>.Failure(compliant.Errors);

        return Result<DeviceTileMessageModel>.Success(new() { OperationId = operation.Id, Value = scalar });
    }

    public override Result<DisplayDeviceTileModel> ToDisplay()
    {
        if (!IsConfigurationValid())
            return Result<DisplayDeviceTileModel>.Failure(InvalidConfiguration);

        return Result<DisplayDeviceTileModel>.Success(new()
        {
            Type = Type,
            Value = _tile.SwitchOperation?.Values.OrderByDescending(x => x.ProcessedAtUtc).FirstOrDefault()?.Value,
            Configuration = new() { ["options"] = JsonSerializer.SerializeToNode(Choices) }
        });
    }

    public override DeviceTile AsEntity()
    {
        _tile.Configuration = JsonSerializer.SerializeToNode(configuration)!.AsObject();
        return _tile;
    }
}
