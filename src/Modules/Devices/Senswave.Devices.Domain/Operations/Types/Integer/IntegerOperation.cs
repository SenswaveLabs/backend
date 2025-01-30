using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Operations.Types.Integer;

public sealed class IntegerOperation(
    Operation operation,
    IntegerOperationConfiguration configuration) : BaseOperation(configuration)
{
    #region Errors

    private static readonly Error IntegerIsNotInRange = Error.Failure("IntegerIsNotInRange", "Integer is not matching provided operation range.");
    private static readonly Error PayloadIsNotValidInteger = Error.Failure("PayloadIsNotValidInteger", "Received payload is not valid integer.");

    #endregion

    public IntegerOperationConfiguration Configuration => configuration;

    public override Result<OperationAssembledModel> CreatePayload(JsonNode jsonValue)
    {
        var valueKind = jsonValue.GetValueKind();

        if (valueKind != JsonValueKind.Number)
            return Result<OperationAssembledModel>.Failure(InvalidDataType);

        var value = jsonValue.GetValue<int>();

        if (value < Configuration.Min || value > Configuration.Max)
            return Result<OperationAssembledModel>.Failure(IntegerIsNotInRange);
        
        var data = new OperationValue()
        {
            Operation = operation,
            Value = value,
            ProcessedAtUtc = DateTime.UtcNow,
        };

        if (!Configuration.IsJson)
        {
            var assembled = new OperationAssembledModel 
            { 
                Payload = value.ToString(), 
                Value = data 
            };

            return Result<OperationAssembledModel>.Success(assembled);
        }

        var assembledJson = new OperationAssembledModel 
        { 
            Payload = ToJsonPayload(value), 
            Value = data 
        };

        return Result<OperationAssembledModel>.Success(assembledJson);
    }

    public override Result<OperationValue> ProcessPayload(string payload)
    {
        if (!Configuration.IsJson) 
        {
            var result = int.TryParse(payload, out int parsedValue);

            if (!result)
                return Result<OperationValue>.Failure(PayloadIsNotValidInteger);

            if (parsedValue < Configuration.Min || parsedValue > Configuration.Max)
                return Result<OperationValue>.Failure(IntegerIsNotInRange);

            var operationValue = new OperationValue
            {
                Operation = operation,
                Value = parsedValue,
                ProcessedAtUtc = DateTime.UtcNow
            };

            return Result<OperationValue>.Success(operationValue);
        }

        var readResult = FromJsonPayload(payload);

        if (readResult.IsFailure)
            return Result<OperationValue>.Failure(readResult.Errors);

        var kind = readResult.Data.GetValueKind();

        if (JsonValueKind.Number != kind)
            return Result<OperationValue>.Failure(PayloadIsNotValidInteger);

        var value = readResult.Data.GetValue<int>();

        if (value < Configuration.Min || value > Configuration.Max)
            return Result<OperationValue>.Failure(IntegerIsNotInRange);

        var operationValueFromJson = new OperationValue
        {
            Operation = operation,
            Value = value,
            ProcessedAtUtc = DateTime.UtcNow
        };

        return Result<OperationValue>.Success(operationValueFromJson);
    }

    public override async Task<Result<JsonObject>> ValidateConfiguration()
    {
        var validator = new IntegerOperationValidator();

        var validationResult = await validator.ValidateAsync(this);

        if (!validationResult.IsValid)
            return validationResult.ToResult<JsonObject>();

        var configuration = ToConfiguration();

        return Result<JsonObject>.Success(configuration);
    }


    #region Protected

    protected override JsonObject ToConfiguration()
    {
        var configuration = base.ToConfiguration();
        configuration["min"] = Configuration.Min;
        configuration["max"] = Configuration.Max;
        
        return configuration;
    }

    #endregion
}
