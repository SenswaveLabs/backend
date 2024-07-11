using System.Text.Json.Serialization;
using Newtonsoft.Json.Linq;
using Senswave.Abstractions.Resulting;
using Senswave.Shared.Resulting;

namespace Senswave.Devices.Domain.Operations.Types.Boolean;

public class BooleanOperation : BaseOperation
{
    private static readonly Error InvalidValue = Error.Failure("InvalidInputValue");
    private static readonly Error InvalidPayload = Error.Failure("InvalidPayload");
    private static readonly string On = "true";
    private static readonly string Off = "false";

    public const string TreatAsStringName = "treatAsString";

    [JsonPropertyName(TreatAsStringName)]
    public bool TreatAsString { get; set; }

    public override IResult<object> AssembleMessage(string value)
    {
        if (value != On && value != Off)
            return Result<object>.Failure([InvalidValue]);

        object current = value;

        if (!TreatAsString)
            current = value == On;

        if (!IsJson)
            return Result<object>.Success(current);

        var payload = PrepareJsonPayload(current);

        return Result<object>.Success(payload);
    }

    public override IResult<string> ProcessMessage(string payload)
    {
        if (!IsJson)
        {
            if (payload != On && payload != Off)
                return Result<string>.Failure([InvalidPayload]);

            return Result<string>.Success(payload);
        }

        var data = ReadJsonField(payload);

        if (data.Type == JTokenType.String && TreatAsString)
        {
            var currentString = data.Value<string>()?.ToLowerInvariant();

            if (currentString != Off && currentString != On)
                return Result<string>.Failure([InvalidPayload]);

            return Result<string>.Success(currentString);
        }

        if (data.Type != JTokenType.Boolean)
            return Result<string>.Failure([InvalidDataType]);

        var current = data.Value<bool>()
            .ToString()
            .ToLowerInvariant();

        return Result<string>.Success(current);
    }
}
