using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Models;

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

    public override Result<OperationAssembledModel> AssembleMessage(string data)
    {
        var success = ParseNumber(data, out var parsedData);

        if (!success)
            return Result<OperationAssembledModel>.Failure([FailedToParse]);

        var value = PreprocessValue(parsedData);

        if (!IsJson)
            return Result<OperationAssembledModel>.Success(new OperationAssembledModel { Payload = value, Value = value.ToString(CultureInfo.InvariantCulture) });

        var payload = PrepareJsonPayload(value);

        return Result<OperationAssembledModel>.Success(new OperationAssembledModel { Payload = payload, Value = value.ToString(CultureInfo.InvariantCulture) });
    }

    public override Result<string> ProcessMessage(string payload)
    {
        if (!IsJson)
        {
            if (!ParseNumber(payload, out var value))
                return Result<string>.Failure([FailedToParse]);

            value = PreprocessValue(value);

            return Result<string>.Success(value.ToString(CultureInfo.InvariantCulture));
        }

        var data = ReadJsonField(payload);

        if (data.Type != JTokenType.Float)
            return Result<string>.Failure([InvalidDataType]);

        var preprocessedValue = PreprocessValue(data.Value<double>());

        return Result<string>.Success(preprocessedValue.ToString(CultureInfo.InvariantCulture));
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

    public static bool ParseNumber(string data, out double value)
    {
        value = 0.0;

        if (data.Contains('.') && data.Contains(','))
        {
            return false;
        }

        data = data.Replace(",", ".");

        if (Regex.IsMatch(data, @"^-?(\d+([.,]\d+)?)$"))
        {
            return double.TryParse(data, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        return false;
    }
}
