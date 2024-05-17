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
    public IResult<string> PrepareMessage(Operation operation, string value)
    {
        try
        {
            var processedValue = ProcessValue(operation, value);

            if (!operation.IsJsonMatch)
                return Result<string>.Success(processedValue);

            var jsonPatyload = CreateJsonPayload(operation, processedValue);

            return Result<string>.Success(jsonPatyload);
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to prepare message for operation {operation}: {message}", operation, ex.Message);
            return Result<string>.Failure([]);
        }
    }

    private static string CreateJsonPayload(Operation operation, string processedValue)
    {
        var configuration = JObject.Parse(operation.OperationConfiguration)!;

        var fields = configuration
            .GetValue("jsonFieldName")!
            .ToObject<string[]>()!;

        JObject payload = null;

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

    private static string ProcessValue(Operation operation, string value)
    {
        if (operation.OperationType == OperationType.TextValue)
            return value;

        if (operation.OperationType == OperationType.BooleanValue)
        {
            var configuration = JObject.Parse(operation.OperationConfiguration)!;

            if (value == "on")
            {
                return configuration.GetValue(BooleanOperation.FieldOnName)!.ToObject<string>()!;
            }

            if (value == "off")
            {
                return configuration.GetValue(BooleanOperation.FieldOffName)!.ToObject<string>()!;
            }

            throw new InvalidDataException("Value not supported");
        }

        if (operation.OperationType == OperationType.NumberValue)
        {
            var configuration = JObject.Parse(operation.OperationConfiguration)!;

            var hasValueCheck = configuration.GetValue(NumericOperation.RangedFieldName)!.ToObject<string>() == NumericOperation.RangedType;
            var isInteger = configuration.GetValue(NumericOperation.TypeFieldName)!.ToObject<string>() == NumericOperation.IntegerType;

            if (isInteger)
            {
                var intValue = int.Parse(value);

                if (!hasValueCheck)
                    return intValue.ToString();

                var intMax = configuration.GetValue(IntegerOperation.MaximalValueName)!.ToObject<int>();
                var intMin = configuration.GetValue(IntegerOperation.MinimalValueName)!.ToObject<int>();

                if (intMax < intValue)
                    return intMax.ToString();

                if (intMin > intValue)
                    return intMin.ToString();

                return intValue.ToString();
            }

            var doubleValue = double.Parse(value);

            if (!hasValueCheck)
                return doubleValue.ToString();

            var max = configuration.GetValue(IntegerOperation.MaximalValueName)!.ToObject<double>();
            var min = configuration.GetValue(IntegerOperation.MinimalValueName)!.ToObject<double>();

            if (max < doubleValue)
                return max.ToString();

            if (min > doubleValue)
                return min.ToString();

            return doubleValue.ToString();
        }

        throw new InvalidDataException("Operation type not supported");
    }
}
