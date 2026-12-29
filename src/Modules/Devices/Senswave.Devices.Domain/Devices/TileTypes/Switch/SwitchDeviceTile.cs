using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.TileTypes.Base;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Types;
using System.Text.Json;

namespace Senswave.Devices.Domain.Devices.TileTypes.Switch;

public sealed class SwitchDeviceTile(
    DeviceTile tile,
    SwitchDeviceTileConfiguration configuration,
    IOperation switchableOperation,
    ILogger<IDeviceTile> logger) : BaseDeviceTile(tile)
{
    private static readonly Error UnsupportedValue =
        Error.Failure("UnsupportedSwitchValue", "Value must be boolean or empty string for toggle.");

    public SwitchDeviceTileConfiguration Configuration => configuration;

    public override IReadOnlyCollection<Guid> OperationIds => [switchableOperation.Id];

    public override Task<Result> Validate()
    {
        if (switchableOperation.Type != OperationType.Boolean)
        {
            logger.LogError("[TileId: {TileId}] [OperationType: {OperationType}] Invalid operation type for switch tile.", Id, switchableOperation.Type);
            return Task.FromResult(Result.Failure(BaseDeviceTileErrors.InvalidTileOperationType));
        }

        return Task.FromResult(Result.Success());
    }

    public override async Task<Result<DeviceTileMessageModel>> Preprocess(JsonNode value)
    {
        var kind = value.GetValueKind();

        if (kind == JsonValueKind.String && value.GetValue<string>() == string.Empty)
        {
            var currentResult = await switchableOperation.GetCurrentValue();

            JsonValue newValue;
            if (currentResult.IsSuccess)
            {
                var reversed = !currentResult.Data.Value.GetValue<bool>();
                newValue = JsonValue.Create(reversed)!;
                logger.LogWarning("[TileId: {TileId}] No value provided, toggling the last value.", Id);
            }
            else
            {
                newValue = JsonValue.Create(true)!;
                logger.LogWarning("[TileId: {TileId}] No last value found, defaulting to true.", Id);
            }

            return Result<DeviceTileMessageModel>.Success(new DeviceTileMessageModel
            {
                OperationId = _tile.SwitchOperationId!.Value,
                Value = newValue,
            });
        }

        if (kind is JsonValueKind.True or JsonValueKind.False)
        {
            logger.LogInformation("[TileId: {TileId}] Boolean value passed through.", Id);
            return Result<DeviceTileMessageModel>.Success(new DeviceTileMessageModel
            {
                OperationId = _tile.SwitchOperationId!.Value,
                Value = (JsonValue)value,
            });
        }

        logger.LogError("[TileId: {TileId}] [Kind: {Kind}] Unsupported value kind.", Id, kind);
        return Result<DeviceTileMessageModel>.Failure(UnsupportedValue);
    }

    public override Result<DisplayDeviceTileModel> ToDisplay()
    {
        var model = new DisplayDeviceTileModel { Type = Type };

        var latest = _tile.SwitchOperation?.Values
            .OrderByDescending(x => x.ProcessedAtUtc)
            .FirstOrDefault();

        if (latest is not null)
            model.Value = latest.Value;

        return Result<DisplayDeviceTileModel>.Success(model);
    }

    public override DeviceTile AsEntity()
    {
        _tile.Configuration = JsonSerializer.SerializeToNode(configuration)!.AsObject();
        return _tile;
    }
}
