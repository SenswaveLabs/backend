using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Models;

namespace Senswave.Devices.Domain.Devices.TileTypes;

public interface IDeviceTile
{
    /// <summary>
    /// Returns type of tile.
    /// </summary>
    DeviceTileType Type { get; }

    /// <summary>
    /// Returns ids of all operations used by the tile.
    /// </summary>
    IReadOnlyCollection<Guid> OperationIds { get; }

    /// <summary>
    /// Validates tile configuration and its operations.
    /// </summary>
    Task<Result> Validate();

    /// <summary>
    /// Converts a value sent by the user into a message for the tile operation.
    /// </summary>
    Task<Result<DeviceTileMessageModel>> Preprocess(JsonNode value);

    /// <summary>
    /// Creates model for displaying the tile.
    /// </summary>
    Result<DisplayDeviceTileModel> ToDisplay();

    /// <summary>
    /// Converts tile to entity with normalized configuration.
    /// </summary>
    DeviceTile AsEntity();
}
