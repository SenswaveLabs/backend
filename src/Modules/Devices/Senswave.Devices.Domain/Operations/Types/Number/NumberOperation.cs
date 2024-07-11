using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using Senswave.Abstractions.Resulting;
using Senswave.Shared.Resulting;

namespace Senswave.Devices.Domain.Operations.Types.Number;

public class NumberOperation : BaseOperation
{
    private static readonly Error FailedToParse = Error.Failure("FailedToParseNumber");

    public const string MinimalValueName = "minValue";
    public const string MaximalValueName = "maxValue";
    public const string RangedFieldName = "numericTypeCheck";


    [JsonPropertyName(RangedFieldName)]
    public bool IsRanged { get; set; }

    [JsonPropertyName(MinimalValueName)]
    public double? Minimal { get; set; }

    [JsonPropertyName(MaximalValueName)]
    public double? Maximal { get; set; }

    public override IResult<object> AssembleMessage(string data)
    {
        var success = ParseNumber(data, out var parsedData);

        if (!success)
            return Result<object>.Failure([FailedToParse]);

        var value = PreprocessValue(parsedData);

        if (!IsJson)
            return Result<object>.Success(value);

        var payload = PrepareJsonPayload(value);

        return Result<object>.Success(payload);
    }

    private double PreprocessValue(double value)
    {
        if (!IsRanged)
            return value;

        if (Maximal!.Value  < value)
            return Maximal.Value;

        if (Minimal!.Value  > value)
            return Minimal.Value;

        return value;
    }

    public override IResult<string> ProcessMessage(string payload)
    {
        if (!IsJson)
        {
            if (!ParseNumber(payload, out var value))
                return Result<string>.Failure([FailedToParse]);

            value = PreprocessValue(value);

            return Result<string>.Success(value.ToString(new CultureInfo("en-US")));
        }

        var data = ReadJsonField(payload);

        if (data.Type != JTokenType.Float)
            return Result<string>.Failure([InvalidDataType]);

        var preprocessedValue = PreprocessValue(data.Value<double>());

        return Result<string>.Success(preprocessedValue.ToString(new CultureInfo("en-US")));
    }


    private bool ParseNumber(string data,  out double value)
    {
        value = 0.0;
        var cultureInfo = CultureInfo.InvariantCulture;

        if (Regex.IsMatch(data, @"^(:?[\d,-]+\.)*\d+$"))
        {
            cultureInfo = new CultureInfo("en-US");
        }
        else if (Regex.IsMatch(data, @"^(:?[\d.-]+,)*\d+$"))
        {
            cultureInfo = new CultureInfo("de-DE");
        }
        else
        {
            return false;
        }

        return double.TryParse(data, NumberStyles.Number, cultureInfo, out value);
    }
}
