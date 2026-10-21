using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.TileTypes;
using Senswave.Devices.Domain.Devices.TileTypes.Default;
using Senswave.Devices.Domain.Devices.TileTypes.Display;
using Senswave.Devices.Domain.Devices.TileTypes.Switch;
using Senswave.Devices.Domain.Devices.TileTypes.Slider;
using Senswave.Devices.Domain.Devices.TileTypes.Options;
using Senswave.Devices.Domain.Operations.Factory;
using System.Text.Json;

namespace Senswave.Devices.Domain.Devices.Factory;

public class DeviceTileFactory(
    OperationFactory operationFactory,
    ILogger<DeviceTileFactory> logger,
    ILogger<IDeviceTile> tileLogger)
{
    private static readonly Error FailedToCreateTile =
        Error.Failure("FailedToCreateTile", "Failed to create device tile.");

    private static readonly Error UnsupportedTileType =
        Error.Failure("UnsupportedDeviceTileType", "Device tile type is not supported.");

    public Result<IDeviceTile> Create(Device device)
    {
        try
        {
            return device.Tile.Type switch
            {
                DeviceTileType.Default => Result<IDeviceTile>.Success(new DefaultDeviceTile(device.Tile)),
                DeviceTileType.Switch or DeviceTileType.Slider or DeviceTileType.Options => CreateAction(device.Tile),
                DeviceTileType.Display => CreateDisplay(device),
                _ => Result<IDeviceTile>.Failure(UnsupportedTileType),
            };
        }
        catch (JsonException ex)
        {
            logger.LogWarning(ex, "[Device: {deviceId}] Invalid tile configuration.", device.Id);
            return Result<IDeviceTile>.Failure(Error.Validation("InvalidDeviceTileConfiguration", "Device tile configuration is invalid."));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Device: {deviceId}] [TileType: {tileType}] Failed to create tile.",
                device.Id, device.Tile.Type);
            return Result<IDeviceTile>.Failure(FailedToCreateTile);
        }
    }

    private Result<IDeviceTile> CreateAction(DeviceTile tile)
    {
        if (tile.SwitchOperation is null)
        {
            logger.LogError("[Tile: {tileId}] Action operation is null.", tile.Id);
            return Result<IDeviceTile>.Failure(Error.Failure("MissingSwitchOperation", "Action tile requires an operation."));
        }

        var operationResult = operationFactory.Create(tile.SwitchOperation);

        if (operationResult.IsFailure)
        {
            logger.LogError("[Tile: {tileId}] Failed to create operation for action tile.", tile.Id);
            return Result<IDeviceTile>.Failure(operationResult.Errors);
        }

        IDeviceTile interpreted = tile.Type switch
        {
            DeviceTileType.Slider => new SliderDeviceTile(tile,
                JsonSerializer.Deserialize<SliderDeviceTileConfiguration>(tile.Configuration, JsonSerializerOptions.Web)
                    ?? new SliderDeviceTileConfiguration(), operationResult.Data),
            DeviceTileType.Options => new OptionsDeviceTile(tile, operationResult.Data),
            _ => tile.ToSwitchDeviceTile(operationResult.Data, tileLogger)
        };
        return Result<IDeviceTile>.Success(interpreted);
    }

    private Result<IDeviceTile> CreateDisplay(Device device)
    {
        var tile = device.Tile;
        if (tile.DisplayableOperation is null)
        {
            logger.LogError("[Tile: {tileId}] Display operation is null.", tile.Id);
            return Result<IDeviceTile>.Failure(Error.Failure("MissingDisplayOperation", "Display tile requires an operation."));
        }

        var operationResult = operationFactory.Create(tile.DisplayableOperation);

        if (operationResult.IsFailure)
        {
            logger.LogError("[Tile: {tileId}] Failed to create operation for display tile.", tile.Id);
            return Result<IDeviceTile>.Failure(operationResult.Errors);
        }

        return Result<IDeviceTile>.Success(tile.ToDisplayDeviceTile(operationResult.Data, tileLogger, device.Operations));
    }
}
