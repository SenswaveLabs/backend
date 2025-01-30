using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Operations.Types.Boolean;

public sealed class BooleanOperation(
    Operation operation, 
    BooleanOperationConfiguration configuration) : BaseOperation(configuration)
{
    #region Consts

    private const string StringOn = "true";

    private const string StringOff = "false";

    #endregion

    #region Errors

    private static readonly Error JsonFieldIsNotValidBoolean = Error.Failure("JsonFieldIsNotValidBoolean", "Processed value is not valid type.");

    private static readonly Error PayloadIsNotValidBoolean = Error.Failure("PayloadIsNotValidBoolean", "Processed value is not valid type.");

    #endregion

    public BooleanOperationConfiguration Configuration => configuration;

    public override Result<OperationAssembledModel> CreatePayload(JsonNode jsonValue)
    {
        var valueKind = jsonValue.GetValueKind();

        if (valueKind != JsonValueKind.True && valueKind != JsonValueKind.False)
            return Result<OperationAssembledModel>.Failure(InvalidDataType);

        var value = jsonValue.GetValue<bool>();

        var data = new OperationValue()
        {
            Value = value,
            ProcessedAtUtc = DateTime.UtcNow,
        };

        if (!Configuration.IsJson)
        {
            var noJsonPayload = value ? StringOn : StringOff;
            return Result<OperationAssembledModel>.Success(new OperationAssembledModel { Payload = noJsonPayload, Value = data });
        }
        
        var payload = ToJsonPayload(value);

        return Result<OperationAssembledModel>.Success(new OperationAssembledModel { Payload = payload, Value = data });
    }

    public override Result<OperationValue> ProcessPayload(string payload)
    {
        if (!Configuration.IsJson)
        {
            if (payload != StringOn && payload != StringOff)
                return Result<OperationValue>.Failure(PayloadIsNotValidBoolean);

            var operationValue = new OperationValue
            {
                Operation = operation,
                InternalValue = new()
                {
                    ["value"] = payload == StringOn
                },
                ProcessedAtUtc = DateTime.UtcNow
            };

            return Result<OperationValue>.Success(operationValue);
        }

        var readResult = FromJsonPayload(payload);

        if (readResult.IsFailure)
            return Result<OperationValue>.Failure(readResult.Errors);

        var kind = readResult.Data.GetValueKind();

        if (JsonValueKind.True == kind)
        {
            var operationValue = new OperationValue
            {
                Operation = operation,
                InternalValue = new()
                {
                    ["value"] = true
                },
                ProcessedAtUtc = DateTime.UtcNow
            };
            return Result<OperationValue>.Success(operationValue);
        }

        if (JsonValueKind.False == kind)
        {
            var operationValue = new OperationValue
            {
                Operation = operation,
                InternalValue = new()
                {
                    ["value"] = false
                },
                ProcessedAtUtc = DateTime.UtcNow
            };
            return Result<OperationValue>.Success(operationValue);
        }

        return Result<OperationValue>.Failure(JsonFieldIsNotValidBoolean);
    }

    public override async Task<Result<JsonObject>> ValidateConfiguration()
    {
        var validator = new BooleanOperationValidator();

        var validationResult = await validator.ValidateAsync(this);

        if (!validationResult.IsValid)
            return validationResult.ToResult<JsonObject>();

        var configuration = ToConfiguration();

        return Result<JsonObject>.Success(configuration);
    }
}
