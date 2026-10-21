using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Devices.TileTypes.Base;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Types;
using System.Text.Json;

namespace Senswave.Devices.Domain.Devices.TileTypes.Display;

public sealed class DisplayDeviceTile(
    DeviceTile tile,
    DisplayDeviceTileConfiguration configuration,
    IOperation displayableOperation,
    ILogger<IDeviceTile> logger,
    IList<Operation>? operations = null) : BaseDeviceTile(tile)
{
    private static readonly Error NotSupported =
        Error.Failure("DisplayTileActionNotSupported", "Display tile does not support sending values.");

    private static readonly Error InvalidOperationType =
        Error.Validation("InvalidOperationType", "Display tile requires a Number, Integer or Boolean operation.");

    private static readonly Error InvalidReadings = Error.Validation("InvalidDisplayReadings",
        "Additional readings must use unique Number, Integer or Boolean operations from this device and exclude the primary operation.");

    public DisplayDeviceTileConfiguration Configuration => configuration;

    public override async Task<Result> Validate()
    {
        if (displayableOperation.Type is not (OperationType.Number or OperationType.Integer or OperationType.Boolean))
        {
            logger.LogError("[Tile: {tileId}] Invalid operation type {type} for display tile.", Id, displayableOperation.Type);
            return Result.Failure(InvalidOperationType);
        }

        var validator = new DisplayDeviceTileValidator();
        var validationResult = await validator.ValidateAsync(this);

        if (!validationResult.IsValid)
            return validationResult.ToResult();

        var readingIds = configuration.Readings.Select(reading => reading.OperationId).ToList();
        if (readingIds.Distinct().Count() != readingIds.Count || readingIds.Contains(displayableOperation.Id))
            return Result.Failure(InvalidReadings);

        foreach (var reading in configuration.Readings)
        {
            var operation = operations?.FirstOrDefault(operation => operation.Id == reading.OperationId);
            if (operation is null || operation.Type is not (OperationType.Number or OperationType.Integer or OperationType.Boolean))
                return Result.Failure(InvalidReadings);
        }

        return Result.Success();
    }

    public override Task<Result<DeviceTileMessageModel>> Preprocess(JsonNode value) =>
        Task.FromResult(Result<DeviceTileMessageModel>.Failure(NotSupported));

    public override Result<DisplayDeviceTileModel> ToDisplay()
    {
        var displayConfiguration = JsonSerializer.SerializeToNode(configuration)!.AsObject();
        displayConfiguration["label"] = string.IsNullOrWhiteSpace(configuration.Label)
            ? _tile.DisplayableOperation?.Name : configuration.Label;
        displayConfiguration["operationType"] = displayableOperation.Type.ToString();

        var readings = new JsonArray();
        foreach (var reading in configuration.Readings)
        {
            var operation = operations?.FirstOrDefault(operation => operation.Id == reading.OperationId);
            var value = operation?.Values.OrderByDescending(value => value.ProcessedAtUtc).FirstOrDefault()?.Value;
            readings.Add(new JsonObject
            {
                ["operationId"] = reading.OperationId,
                ["label"] = string.IsNullOrWhiteSpace(reading.Label) ? operation?.Name ?? string.Empty : reading.Label,
                ["unit"] = reading.Unit,
                ["operationType"] = operation?.Type.ToString(),
                ["value"] = value?.GetValueKind() is JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False ? value.DeepClone() : null
            });
        }
        displayConfiguration["readings"] = readings;
        var model = new DisplayDeviceTileModel { Type = Type, Configuration = displayConfiguration };

        var latest = _tile.DisplayableOperation?.Values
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
