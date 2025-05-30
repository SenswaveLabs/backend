using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.Types.Base;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Operations.Types.Boolean;

public sealed class BooleanOperation(
    Operation operation, 
    BooleanOperationConfiguration configuration,
    ILogger<IOperation> logger) : BaseOperation(operation, configuration)
{
    #region Consts

    private const string StringOn = "true";

    private const string StringOff = "false";

    #endregion

    public new BooleanOperationConfiguration Configuration => configuration;

    public override Result<OperationAssembledModel> CreatePayload(JsonValue jsonValue)
    {
        try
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

            var payload = configuration.ToJsonStringPayload(value);

            return Result<OperationAssembledModel>.Success(new OperationAssembledModel { Payload = payload, Value = data });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Operation: {operationId}] [OperationType: {operationType}] Failed to create boolean payload.",
                _operation.Id,
                _operation.Type);

            return Result<OperationAssembledModel>.Failure(FailedToCreatePayload);
        }
    }

    public override Result<OperationValue> ProcessPayload(string payload)
    {
        try
        {
            if (!Configuration.IsJson)
            {
                if (payload != StringOn && payload != StringOff)
                    return Result<OperationValue>.Failure(Error.Failure("PayloadIsNotValidBoolean", "Processed value is not valid type."));

                var operationValue = new OperationValue
                {
                    Operation = _operation,
                    InternalValue = new()
                    {
                        ["value"] = payload == StringOn
                    },
                    ProcessedAtUtc = DateTime.UtcNow
                };

                return Result<OperationValue>.Success(operationValue);
            }

            var readResult = Configuration.FromJsonStringPayload(payload);

            if (readResult.IsFailure)
                return Result<OperationValue>.Failure(readResult.Errors);

            var kind = readResult.Data.GetValueKind();

            if (JsonValueKind.True == kind)
            {
                var operationValue = new OperationValue
                {
                    Operation = _operation,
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
                    Operation = _operation,
                    InternalValue = new()
                    {
                        ["value"] = false
                    },
                    ProcessedAtUtc = DateTime.UtcNow
                };
                return Result<OperationValue>.Success(operationValue);
            }

            return Result<OperationValue>.Failure(Error.Failure("JsonFieldIsNotValidBoolean", "Processed value is not valid type."));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Operation: {operationId}] [OperationType: {operationType}] Failed to process boolean payload.",
                _operation.Id,
                _operation.Type);

            return Result<OperationValue>.Failure(FailedToProcessPayload);
        }
    }

    public override async Task<Result> Validate(CancellationToken cancellationToken = default)
    {
        var validator = new BooleanOperationValidator();

        var validationResult = await validator.ValidateAsync(this, cancellationToken);

        if (!validationResult.IsValid)
            return validationResult.ToResult();

        return Result.Success();
    }

    public override Task<Result> IsValueCompliant(JsonValue value)
    {
        try
        {
            var valueKind = value.GetValueKind();

            if (valueKind != JsonValueKind.True && valueKind != JsonValueKind.False)
                return Task.FromResult(Result.Failure(ValueNotCompliant));

            return Task.FromResult(Result.Success());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Operation: {operationId}] [OperationType: {operationType}] Failed to check if value is compliant with boolean operation.",
                _operation.Id,
                _operation.Type);

            return Task.FromResult(Result.Failure(Error.Failure("ErroWhenCheckingCompliance")));
        }
    }

    public override Operation ToOperation()
    {
        _operation.Configuration = configuration.ToBaseConfiguration();
        return _operation;
    }
}
