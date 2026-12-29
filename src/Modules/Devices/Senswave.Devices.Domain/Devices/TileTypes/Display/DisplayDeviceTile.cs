using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.TileTypes.Base;
using Senswave.Devices.Domain.Operations.Entities;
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
    internal static readonly OperationType[] SupportedOperationTypes =
        [OperationType.Number, OperationType.Integer, OperationType.Boolean];

    public DisplayDeviceTileConfiguration Configuration => configuration;

    public Guid PrimaryOperationId => displayableOperation.Id;

    public override IReadOnlyCollection<Guid> OperationIds =>
        [displayableOperation.Id, .. configuration.Readings.Select(reading => reading.OperationId)];

    internal Operation? FindOperation(Guid operationId) =>
        operations?.FirstOrDefault(operation => operation.Id == operationId);

    public override async Task<Result> Validate()
    {
        if (!SupportedOperationTypes.Contains(displayableOperation.Type))
        {
            logger.LogError("[TileId: {TileId}] [OperationType: {OperationType}] Invalid operation type for display tile.", Id, displayableOperation.Type);
            return Result.Failure(BaseDeviceTileErrors.InvalidDisplayTileOperationType);
        }

        var validationResult = await new DisplayDeviceTileValidator().ValidateAsync(this);

        return validationResult.IsValid
            ? Result.Success()
            : validationResult.ToResult();
    }

    public override Task<Result<DeviceTileMessageModel>> Preprocess(JsonNode value) =>
        Task.FromResult(Result<DeviceTileMessageModel>.Failure(BaseDeviceTileErrors.ActionNotSupported));

    public override Result<DisplayDeviceTileModel> ToDisplay()
    {
        var displayConfiguration = JsonSerializer.SerializeToNode(configuration)!.AsObject();
        displayConfiguration["label"] = string.IsNullOrWhiteSpace(configuration.Label)
            ? _tile.DisplayableOperation?.Name : configuration.Label;
        displayConfiguration["operationType"] = displayableOperation.Type.ToString();

        var readings = new JsonArray();
        foreach (var reading in configuration.Readings)
        {
            var operation = FindOperation(reading.OperationId);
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
