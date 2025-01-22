using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Operations.Types.Boolean;

public class BooleanOperation(
    Operation operation, 
    BooleanOperationConfiguration configuration) : BaseOperation(configuration)
{
    // TODO Make it hidden
    public const string StringOn = "true";
    public const string StringOff = "false";

    public BooleanOperationConfiguration Configuration => configuration;

    public override JsonObject ToConfiguration() => base.ToConfiguration();

    public override async Task<Result> Validate()
    {
        var validator = new BooleanOperationValidator();

        var validationResult = await validator.ValidateAsync(this);

        if (!validationResult.IsValid)
            return validationResult.ToResult();

        return Result.Success();
    }

    public override Result<OperationAssembledModel> Assemble(JsonNode jsonValue)
    {
        var valueKind = jsonValue.GetValueKind();

        if (valueKind != JsonValueKind.True && valueKind != JsonValueKind.False)
            return Result<OperationAssembledModel>.Failure(InvalidValue);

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
        
        var payload = PrepareJsonPayload(value);

        return Result<OperationAssembledModel>.Success(new OperationAssembledModel { Payload = payload, Value = data });
    }

    public override Result<OperationValue> Process(string payload)
    {
        if (!Configuration.IsJson)
        {
            if (payload != StringOn && payload != StringOff)
                return Result<OperationValue>.Failure(InvalidPayload);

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

        var readResult = ReadJson(payload);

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

        return Result<OperationValue>.Failure(InvalidValue);
    }
}
