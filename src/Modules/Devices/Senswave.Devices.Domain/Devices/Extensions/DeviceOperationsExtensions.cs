using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;

namespace Senswave.Devices.Domain.Devices.Extensions;

public static class DeviceOperationsExtensions
{
    private const string ReadingsKey = "readings";
    private const string OperationIdKey = "operationId";

    /// <summary>
    /// Stops the tile and the presence of the device from using the given operations, before they are deleted.
    /// Returns true when the tile or the presence changed.
    /// </summary>
    public static bool RemoveOperations(this Device device, IReadOnlyCollection<Guid> operationIds)
    {
        var tileChanged = device.Tile.RemoveOperations(operationIds);
        var presenceChanged = device.Presence?.RemoveOperations(operationIds) ?? false;

        return tileChanged || presenceChanged;
    }

    /// <summary>
    /// When the main operation of the tile is removed, the tile becomes <see cref="DeviceTileType.Default"/>.
    /// When only additional readings are removed, those readings are removed and the tile stays.
    /// Returns true when the tile changed.
    /// </summary>
    public static bool RemoveOperations(this DeviceTile tile, IReadOnlyCollection<Guid> operationIds)
    {
        var usesMainOperation =
            (tile.SwitchOperationId is { } switchOperationId && operationIds.Contains(switchOperationId)) ||
            (tile.DisplayableOperationId is { } displayableOperationId && operationIds.Contains(displayableOperationId));

        if (usesMainOperation)
        {
            tile.Type = DeviceTileType.Default;
            tile.Configuration = [];
            tile.SwitchOperation = null;
            tile.SwitchOperationId = null;
            tile.DisplayableOperation = null;
            tile.DisplayableOperationId = null;
            tile.UpdatedAtUtc = DateTime.UtcNow;
            return true;
        }

        if (tile.Type != DeviceTileType.Display || tile.Configuration[ReadingsKey] is not JsonArray readings)
            return false;

        var removedReadings = readings
            .Where(reading => ReadOperationId(reading) is { } operationId && operationIds.Contains(operationId))
            .ToList();

        if (removedReadings.Count == 0)
            return false;

        // A new object is assigned, because the database tracks the configuration by reference.
        var configuration = tile.Configuration.DeepClone().AsObject();
        configuration[ReadingsKey] = new JsonArray([.. readings
            .Except(removedReadings)
            .Select(reading => reading?.DeepClone())]);

        tile.Configuration = configuration;
        tile.UpdatedAtUtc = DateTime.UtcNow;
        return true;
    }

    /// <summary>
    /// When the presence operation is removed, the presence becomes <see cref="DevicePresenceType.Default"/>.
    /// Returns true when the presence changed.
    /// </summary>
    public static bool RemoveOperations(this DevicePresence presence, IReadOnlyCollection<Guid> operationIds)
    {
        if (presence.OperationId is not { } operationId || !operationIds.Contains(operationId))
            return false;

        presence.Type = DevicePresenceType.Default;
        presence.Operation = null;
        presence.OperationId = null;
        presence.UpdatedAtUtc = DateTime.UtcNow;
        return true;
    }

    private static Guid? ReadOperationId(JsonNode? reading)
    {
        if (reading?[OperationIdKey] is not JsonValue value)
            return null;

        if (value.TryGetValue<Guid>(out var operationId))
            return operationId;

        return value.TryGetValue<string>(out var text) && Guid.TryParse(text, out operationId)
            ? operationId
            : null;
    }
}
