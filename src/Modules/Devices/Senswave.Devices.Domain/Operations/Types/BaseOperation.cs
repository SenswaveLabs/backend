using Newtonsoft.Json.Linq;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Exceptions;
using Senswave.Shared.Resulting;
using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Operations.Types;

public abstract class BaseOperation : IOperation
{
    protected static readonly Error InvalidDataType = Error.Failure("InvalidDataType");

    public const string JsonNamesArrayName = "jsonFieldName";
    public const string IsJsonName = "isJson";

    [JsonPropertyName(IsJsonName)]
    public bool IsJson { get; set; }

    [JsonPropertyName(JsonNamesArrayName)]
    public string[] JsonNames { get; set; } = [];

    public abstract IResult<object> AssembleMessage(string value);
    public abstract IResult<string> ProcessMessage(string payload);

    protected string PrepareJsonPayload(object endValue)
    {
        JObject? payload = null;

        for (int i = JsonNames.Length - 1; i >= 0; i--)
        {
            if (payload is null)
            {
                payload = new JObject(new JProperty(JsonNames[i], endValue));
            }
            else
            {
                payload = new JObject(new JProperty(JsonNames[i], payload));
            }
        }

        return payload!.ToString();
    }

    protected JToken ReadJsonField(string payload)
    {
        try
        {
            var jsonPayload = JObject.Parse(payload);

            var last = JsonNames[^1];

            foreach (var name in JsonNames[..^1])
            {
                jsonPayload = (JObject)jsonPayload.GetValue(name)!;
            }

            return jsonPayload.GetValue(last)!;
        }
        catch (Exception)
        {
            throw new FailedToReadFieldException();
        }
    }
}
