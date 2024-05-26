using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.Models.Numeric;
using Senswave.Devices.Domain.Operations.Services;

namespace Senswave.Devices.Application.Operations.Services.MessageAssemblers;

public class SimpleMessageAssembler(ILogger<SimpleMessageAssembler> logger) : IMessageAssembler
{
    public IResult<object> PrepareMessage(Operation operation, string value)
    {
        try
        {
            var processedValue = ProcessValue(operation, value);

            if (!operation.IsJsonMatch)
                return Result<object>.Success(processedValue);

            var jsonPatyload = CreateJsonPayload(operation, processedValue);

            return Result<object>.Success(jsonPatyload);
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to prepare message for operation {operation}: {message}", operation, ex.Message);
            return Result<object>.Failure([]);
        }
    }

    private static object ProcessValue(Operation operation, string value)
    {
        if (operation.OperationType == OperationType.TextValue)
            return value;

        if (operation.OperationType == OperationType.BooleanValue)
        {
            var configuration = JObject.Parse(operation.OperationConfiguration)!;

            var treatAsString = configuration
                .GetValue(BooleanOperation.TreatAsString)?
                .ToObject<bool>() ?? false;

            if (value == "on")
            {
                if (!treatAsString)
                    return true;
                
                return configuration
                    .GetValue(BooleanOperation.FieldOnName)!
                    .ToObject<string>()!;
            }

            if (value == "off")
            {
                if (!treatAsString)
                    return false;

                return configuration
                    .GetValue(BooleanOperation.FieldOffName)!
                    .ToObject<string>()!;
            }

            throw new InvalidDataException("Value not supported");
        }

        if (operation.OperationType == OperationType.NumberValue)
        {
            var configuration = JObject.Parse(operation.OperationConfiguration)!;

            var hasValueCheck = configuration
                .GetValue(NumericOperation.RangedFieldName)!
                .ToObject<bool>();

            var isInteger = configuration
                .GetValue(NumericOperation.TypeFieldName)!
                .ToObject<bool>();

            if (isInteger)
            {
                var intValue = int.Parse(value);

                if (!hasValueCheck)
                    return intValue;

                var intMax = configuration.GetValue(IntegerOperation.MaximalValueName)!.ToObject<int>();
                var intMin = configuration.GetValue(IntegerOperation.MinimalValueName)!.ToObject<int>();

                if (intMax < intValue)
                    return intMax;

                if (intMin > intValue)
                    return intMin;

                return intValue;
            }

            var doubleValue = double.Parse(value);

            if (!hasValueCheck)
                return doubleValue;

            var max = configuration.GetValue(IntegerOperation.MaximalValueName)!.ToObject<double>();
            var min = configuration.GetValue(IntegerOperation.MinimalValueName)!.ToObject<double>();

            if (max < doubleValue)
                return max;

            if (min > doubleValue)
                return min;

            return doubleValue;
        }

        throw new InvalidDataException("Operation type not supported");
    }

    private static string CreateJsonPayload(Operation operation, object processedValue)
    {
        var configuration = JObject.Parse(operation.OperationConfiguration)!;

        var fields = configuration
            .GetValue("jsonFieldName")!
            .ToObject<string[]>()!;

        JObject? payload = null;

        for (int i = fields.Length - 1; i >= 0; i--)
        {
            if (payload is null)
            {
                payload = new JObject(new JProperty(fields[i], processedValue));
            }
            else
            {
                payload = new JObject(new JProperty(fields[i], payload));
            }
        }

        return payload!.ToString();
    }
}
