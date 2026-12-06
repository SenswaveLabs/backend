namespace Senswave.Devices.Domain.Devices.TileTypes.Base;

public static class BaseDeviceTileErrors
{
    public static Error TileOperationNotFound =>
        Error.NotFound("TileOperationNotFound", "Tile operation is not found for device.");

    public static Error InvalidTileOperationType =>
        Error.Validation("InvalidTileOperationType", "Selected operation type is not supported by this tile.");

    public static Error InvalidDisplayTileOperationType =>
        Error.Validation("InvalidDisplayTileOperationType", "Operation for display tile must be Number, Integer or Boolean.");

    public static Error MissingTileOperation =>
        Error.Failure("MissingTileOperation", "Tile requires an operation.");

    public static Error UnsupportedTileType =>
        Error.Validation("UnsupportedDeviceTileType", "Device tile type is not supported.");

    public static Error InvalidTileConfiguration =>
        Error.Validation("InvalidDeviceTileConfiguration", "Device tile configuration is invalid.");

    public static Error FailedToCreateTile =>
        Error.Failure("FailedToCreateTile", "Failed to create device tile.");

    public static Error ActionNotSupported =>
        Error.Failure("DeviceTileActionNotSupported", "This tile does not support sending values.");
}
