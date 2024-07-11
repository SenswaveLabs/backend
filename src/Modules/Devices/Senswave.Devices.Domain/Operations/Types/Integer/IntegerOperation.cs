using System.Text.Json.Serialization;
using Newtonsoft.Json.Linq;
using Senswave.Abstractions.Resulting;
using Senswave.Shared.Resulting;

namespace Senswave.Devices.Domain.Operations.Types.Integer;

public class IntegerOperation : BaseOperation
{
    private static readonly Error FailedToParse = Error.Failure("FailedToParseNumber");

    public const string MinimalValueName = "minValue";
    public const string MaximalValueName = "maxValue";
    public const string RangedFieldName = "numericTypeCheck";

    [JsonPropertyName(RangedFieldName)]
    public bool IsRanged { get; set; }

    [JsonPropertyName(MinimalValueName)]
    public int? Minimal { get; set; }

    [JsonPropertyName(MaximalValueName)]
    public int? Maximal { get; set; }

    public override IResult<object> AssembleMessage(string data)
    {
        var success = int.TryParse(data, out var parsedData);

        if (!success)
            return Result<object>.Failure([FailedToParse]);

        var value = PreprocessValue(parsedData);

        if (!IsJson)
            return Result<object>.Success(value);

        var payload = PrepareJsonPayload(value);

        return Result<object>.Success(payload);
    }

    private int PreprocessValue(int value)
    {
        if (!IsRanged)
            return value;

        if (Maximal!.Value < value)
            return Maximal.Value;

        if (Minimal!.Value > value)
            return Minimal.Value;

        return value;
    }

    public override IResult<string> ProcessMessage(string payload)
    {
        if (!IsJson)
        {
            if (!int.TryParse(payload, out var value)) 
                return Result<string>.Failure([FailedToParse]);

            value = PreprocessValue(value);

            return Result<string>.Success(value.ToString());
        }

        var data = ReadJsonField(payload);

        if (data.Type != JTokenType.Integer)
            return Result<string>.Failure([InvalidDataType]);

        int preprocessedValue = PreprocessValue(data.Value<int>());

        return Result<string>.Success(preprocessedValue.ToString());
    }
}
