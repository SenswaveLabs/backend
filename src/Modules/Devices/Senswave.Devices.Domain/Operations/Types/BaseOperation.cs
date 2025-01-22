using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Operations.Types;

public abstract class BaseOperation(BaseOperationConfiguration configuration)
{
    protected static readonly Error InvalidPayload = Error.Failure("InvalidPayload");
    protected static readonly Error InvalidValue = Error.Failure("InvalidValue");
    protected static readonly Error InvalidDataType = Error.Failure("InvalidDataType");
    protected static readonly Error FailedToParePayload = Error.Failure("FailedToParePayload");
    protected static readonly Error FailedToReadField = Error.Failure("FailedToReadField");

    public abstract Task<Result> Validate();

    public virtual JsonObject ToConfiguration() => new()
    {
        ["isJson"] = configuration.IsJson,
        ["jsonNames"] = new JsonArray(configuration.JsonNames.Select(x => JsonValue.Create(x)).ToArray())
    };

    public abstract Result<OperationValue> Process(string payload);
    public abstract Result<OperationAssembledModel> Assemble(JsonNode value);

    protected string PrepareJsonPayload(bool endValue)
    {
        JsonObject? payload = null;

        var names = configuration.JsonNames;

        for (int i = names.Length - 1; i >= 0; i--)
        {
            if (payload is null)
            {
                payload = new JsonObject 
                { 
                    [names[i]] = endValue 
                };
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

    protected Result<JsonNode> ReadJson(string payload)
    {
        try
        {
            var jsonPayload = JsonObject.Parse(payload)!.AsObject()!;

            var last = configuration.JsonNames[^1];

            foreach (var name in configuration.JsonNames[..^1])
            {
                jsonPayload = jsonPayload![name] as JsonObject;

                if (jsonPayload == null)
                    Result<JsonNode>.Failure(FailedToReadField);
            }

            var result = jsonPayload![last];

            if (result == null)
                Result<JsonNode>.Failure(FailedToReadField);
            
            return Result<JsonNode>.Success(result!);
        }
        catch (JsonException)
        {
            return Result<JsonNode>.Failure(FailedToParePayload);
        }
    }
}
