using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Operations.Types;

public abstract class BaseOperation(BaseOperationConfiguration configuration)
{
    #region Errors

    protected static readonly Error InvalidDataType = Error.Failure("InvalidDataType", "Received value is not matching operation type.");

    private static readonly Error FailedToReadJson = Error.Failure("FailedToReadJson", "Received payload is not valid json.");
    private static readonly Error FailedToReadFieldFromJson = Error.Failure("FailedToReadFieldFromJson", "Failed to read proper value from json.");

    #endregion

    public abstract Result<OperationAssembledModel> CreatePayload(JsonNode value);
    public abstract Result<OperationValue> ProcessPayload(string payload);
    public abstract Task<Result<JsonObject>> ValidateConfiguration();

    #region Protected

    protected virtual JsonObject ToConfiguration() => new()
    {
        ["isJson"] = configuration.IsJson,
        ["jsonNames"] = new JsonArray(configuration.JsonNames.Select(x => JsonValue.Create(x)).ToArray())
    };

    protected string ToJsonPayload(object endValue)
    {
        JsonObject? payload = null;

        var names = configuration.JsonNames;

        for (int i = names.Length - 1; i >= 0; i--)
        {
            if (payload is null)
            {
                if (endValue is bool boolValue)
                {
                    payload = new JsonObject { [names[i]] = boolValue };
                }
                else if (endValue is string stringValue)
                {
                    payload = new JsonObject { [names[i]] = stringValue };
                }
                else if (endValue is int intValue)
                {
                    payload = new JsonObject { [names[i]] = intValue };
                }
                else if (endValue is double doubleValue)
                {
                    payload = new JsonObject { [names[i]] = doubleValue };
                }
                else
                {
                    throw new InvalidOperationException($"Unsupported type for endValue: {endValue.GetType().Name}");
                }
            }
            else
            {
                payload = new JsonObject 
                { 
                    [names[i]] = payload 
                };
            }
        }

        return payload!.ToJsonString();
    }

    protected Result<JsonNode> FromJsonPayload(string payload)
    {
        try
        {
            var jsonPayload = JsonObject.Parse(payload)!.AsObject()!;

            var last = configuration.JsonNames[^1];

            foreach (var name in configuration.JsonNames[..^1])
            {
                jsonPayload = jsonPayload![name] as JsonObject;

                if (jsonPayload == null)
                    Result<JsonNode>.Failure(FailedToReadFieldFromJson);
            }

            var result = jsonPayload![last];

            if (result == null)
                Result<JsonNode>.Failure(FailedToReadFieldFromJson);
            
            return Result<JsonNode>.Success(result!);
        }
        catch (JsonException)
        {
            return Result<JsonNode>.Failure(FailedToReadJson);
        }
    }

    #endregion
}
