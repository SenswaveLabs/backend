using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.TileTypes;
using Senswave.Devices.Domain.Devices.TileTypes.Base;
using Senswave.Devices.Domain.Devices.TileTypes.Default;
using Senswave.Devices.Domain.Devices.TileTypes.Display;
using Senswave.Devices.Domain.Devices.TileTypes.Options;
using Senswave.Devices.Domain.Devices.TileTypes.Slider;
using Senswave.Devices.Domain.Devices.TileTypes.Switch;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Types;
using System.Text.Json;

namespace Senswave.Devices.Domain.Devices.Factory;

public class DeviceTileFactory(
    OperationFactory operationFactory,
    ILogger<DeviceTileFactory> logger,
    ILogger<IDeviceTile> tileLogger)
{
    /// <summary>
    /// Sets a new tile on the device, validates it and normalizes its configuration.
    /// The device must have its operations loaded.
    /// </summary>
    public async Task<Result<IDeviceTile>> Initialize(
        Device device,
        DeviceTileType type,
        Guid? operationId,
        Guid? displayableOperationId,
        JsonObject? configuration)
    {
        var tile = device.Tile;

        if (tile.Type != type)
            tile.Configuration = [];

        if (configuration is not null && type != DeviceTileType.Default)
            tile.Configuration = configuration.DeepClone().AsObject();

        tile.SwitchOperation = null;
        tile.SwitchOperationId = null;
        tile.DisplayableOperation = null;
        tile.DisplayableOperationId = null;
        tile.Type = type;

        if (type != DeviceTileType.Default)
        {
            var usesDisplayableOperation = type == DeviceTileType.Display;
            var tileOperationId = usesDisplayableOperation ? displayableOperationId : operationId;
            var operation = device.Operations.FirstOrDefault(x => x.Id == tileOperationId);

            if (operation is null)
            {
                logger.LogWarning("[Device: {deviceId}] [TileType: {tileType}] Tile operation not found.", device.Id, type);
                return Result<IDeviceTile>.Failure(BaseDeviceTileErrors.TileOperationNotFound);
            }

            if (usesDisplayableOperation)
            {
                tile.DisplayableOperation = operation;
                tile.DisplayableOperationId = operation.Id;
            }
            else
            {
                tile.SwitchOperation = operation;
                tile.SwitchOperationId = operation.Id;
            }
        }

        var created = Create(device);

        if (created.IsFailure)
            return created;

        var validation = await created.Data.Validate();

        if (validation.IsFailure)
        {
            logger.LogWarning("[Device: {deviceId}] [TileType: {tileType}] Tile validation failed.", device.Id, type);
            return Result<IDeviceTile>.Failure(validation.Errors);
        }

        created.Data.AsEntity();

        return created;
    }

    public Result<IDeviceTile> Create(Device device)
    {
        var tile = device.Tile;

        try
        {
            return tile.Type switch
            {
                DeviceTileType.Default => Result<IDeviceTile>.Success(tile.ToDefaultDeviceTile()),
                DeviceTileType.Switch => WithOperation(tile, tile.SwitchOperation,
                    operation => tile.ToSwitchDeviceTile(operation, tileLogger)),
                DeviceTileType.Slider => WithOperation(tile, tile.SwitchOperation,
                    operation => tile.ToSliderDeviceTile(operation)),
                DeviceTileType.Options => WithOperation(tile, tile.SwitchOperation,
                    operation => tile.ToOptionsDeviceTile(operation)),
                DeviceTileType.Display => WithOperation(tile, tile.DisplayableOperation,
                    operation => tile.ToDisplayDeviceTile(operation, tileLogger, device.Operations)),
                _ => Result<IDeviceTile>.Failure(BaseDeviceTileErrors.UnsupportedTileType),
            };
        }
        catch (JsonException ex)
        {
            logger.LogWarning(ex, "[Device: {deviceId}] Invalid tile configuration.", device.Id);
            return Result<IDeviceTile>.Failure(BaseDeviceTileErrors.InvalidTileConfiguration);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Device: {deviceId}] [TileType: {tileType}] Failed to create tile.", device.Id, tile.Type);
            return Result<IDeviceTile>.Failure(BaseDeviceTileErrors.FailedToCreateTile);
        }
    }

    private Result<IDeviceTile> WithOperation(DeviceTile tile, Operation? operation, Func<IOperation, IDeviceTile> create)
    {
        if (operation is null)
        {
            logger.LogError("[Tile: {tileId}] [TileType: {tileType}] Tile operation is missing.", tile.Id, tile.Type);
            return Result<IDeviceTile>.Failure(BaseDeviceTileErrors.MissingTileOperation);
        }

        var operationResult = operationFactory.Create(operation);

        if (operationResult.IsFailure)
        {
            logger.LogError("[Tile: {tileId}] [TileType: {tileType}] Failed to create tile operation.", tile.Id, tile.Type);
            return Result<IDeviceTile>.Failure(operationResult.Errors);
        }

        return Result<IDeviceTile>.Success(create(operationResult.Data));
    }
}
