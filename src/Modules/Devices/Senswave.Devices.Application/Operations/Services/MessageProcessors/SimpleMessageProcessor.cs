using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Exceptions.Interpreter;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.Models.Numeric;
using Senswave.Devices.Domain.Operations.Services;

namespace Senswave.Devices.Application.Operations.Services.MessageProcessors;

public class SimpleMessageProcessor(ILogger<SimpleMessageProcessor> logger) : IMessageProcessor
{
    public IResult<string> ProcessMessage(Operation operation, string payload)
    {
        try
        {
            var configuration = JObject.Parse(operation.OperationConfiguration)!;

            var value = operation.IsJsonMatch ? ReadJsonValue(operation.Id, configuration, payload) : payload;

            var processed = ProcessValueWithConfiguration(configuration, operation.OperationType, value);

            if (string.IsNullOrEmpty(processed))
                return Result<string>.Failure([]);

            return Result<string>.Success(processed);
        }
        catch (FieldNameInterpretationFailed ex)
        {
            logger.LogError("Failed to interprete operation {operation}: {message}", operation, ex.Message);
            return Result<string>.Failure([]);
        }
        catch (InvalidCastException ex)
        {
            logger.LogError("Failed to interprete operation {operation}: {message}", operation, ex.Message);
            return Result<string>.Failure([]);
        }
        catch (FormatException ex)
        {
            logger.LogError("Failed to interprete boolean operation {operation}: {message}", operation, ex.Message);
            return Result<string>.Failure([]);
        }
    }

    private string ReadJsonValue(Guid operation, JObject configuration, string payload)
    {
        try
        {
            var jsonPayload = JObject.Parse(payload);

            var fields = configuration.GetValue(JsonOperation.JsonNamesArrayName)!.ToObject<string[]>()!;
            var last = fields[^1];
            fields = fields[..^1];

            foreach (var name in fields)
            {
                jsonPayload = (JObject)jsonPayload.GetValue(name)!;
            }

            return jsonPayload.GetValue(last)!.ToString();
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to interprete operation {operation}: {message}", operation, ex.Message);
            throw new FieldNameInterpretationFailed();
        }
    }

    private static string ProcessValueWithConfiguration(JObject configuration, OperationType operationType, string value)
    => operationType switch
    {
        OperationType.NumberValue => ProcessNumericValue(configuration, value),
        OperationType.BooleanValue => ProcessBooleanValue(configuration, value),
        OperationType.TextValue => ProcessTextValue(value),
        _ => string.Empty,
    };

    private static string ProcessNumericValue(JObject configuration, string value)
    {
        var type = configuration
            .GetValue(NumericOperation.TypeFieldName)!
            .ToObject<bool>();

        if (type)
            return ProcessInt(configuration, value);

        return ProcessDouble(configuration, value);
    }

    private static string ProcessInt(JObject configuration, string value)
    {
        var isIntNumber = int.TryParse(value, out var currentValue);

        if (!isIntNumber)
            throw new InvalidCastException("Received value is not number.");

        var isRanged = configuration
            .GetValue(NumericOperation.RangedFieldName)!
            .ToObject<bool>();

        if (!isRanged)
            return value;

        var min = configuration
            .GetValue(IntegerOperation.MinimalValueName)!
            .ToObject<int>();

        var max = configuration
            .GetValue(IntegerOperation.MaximalValueName)!
            .ToObject<int>();

        currentValue = Math.Min(Math.Max(min, currentValue), max);

        return currentValue.ToString();
    }

    private static string ProcessDouble(JObject configuration, string value)
    {
        var isNumber = double.TryParse(value, out var currentValue);

        if (!isNumber)
            throw new InvalidCastException("Received value is not number.");

        var isDoubleRanged = configuration
            .GetValue(NumericOperation.RangedFieldName)!
            .ToObject<bool>();

        if (!isDoubleRanged)
            return value;

        var min = configuration
            .GetValue(DoubleOperation.MinimalValueName)!
            .ToObject<double>();

        var max = configuration
            .GetValue(DoubleOperation.MaximalValueName)!
            .ToObject<double>();

        currentValue = Math.Min(Math.Max(min, currentValue), max);

        return currentValue.ToString();
    }

    private static string ProcessBooleanValue(JObject configuration, string value)
    {
        var treatAsString = configuration
            .GetValue(BooleanOperation.TreatAsString)!
            .ToObject<bool>();

        if (!treatAsString)
        {
           return bool.Parse(value) ? "on" : "off";
        }

        var onValue = configuration
            .GetValue(BooleanOperation.FieldOnName)!
            .ToObject<string>();

        if (onValue == value)
            return "on";

        var offValue = configuration.GetValue(BooleanOperation.FieldOffName)!.ToObject<string>();

        if (offValue == value)
            return "off";

        if (string.IsNullOrEmpty(offValue))
            return "off";

        if (string.IsNullOrEmpty(onValue))
            return "on";

        return string.Empty;
    }

    private static string ProcessTextValue(string value)
    {
        if (value.Length > 255)
            return string.Empty;

        return value;
    }
}
