using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Operations.Types;
using Senswave.Devices.Domain.Operations.Types.Boolean;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Operations.Services;

public class OperationService(ILogger<IOperationService> logger) : IOperationService
{
    private static readonly Error InvalidType = Error.Failure("InvalidOperationType", "Operation type is not valid");
    private static readonly Error ParsingFail = Error.Failure("ParsingFail", "Failed to parse configuration.");
    private static readonly Error ValidationFail = Error.Failure("OperationValidationError", "Failed to validate fields.");

    private static readonly Error FailedToProcessConfiguration = Error.Failure("FailedToProcessConfiguration");
    private static readonly Error FailedToAssembleMessage = Error.NotFound("UnexpectedFailPreparingMessage");

    public Result<OperationValue> ProcessMessage(Operation operation, string payload)
    {
        try
        {
            BaseOperation parsedOperation = GetOperation(operation);

            return parsedOperation.Process(payload);
        }
        catch (InvalidCastException ex)
        {
            logger.LogError("Failed to interprete operation {operation}: {message}", operation, ex.Message);
            return Result<OperationValue>.Failure();
        }
        catch (FormatException ex)
        {
            logger.LogError("Failed to interprete operation {operation}: {message}", operation, ex.Message);
            return Result<OperationValue>.Failure();
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to interprete operation {operation}: {message}", operation, ex.Message);
            return Result<OperationValue>.Failure();
        }
    }

    public Result<OperationAssembledModel> AssembleMessage(Operation operation, JsonNode value)
    {
        try
        {
            BaseOperation parsedOperation = GetOperation(operation);

            return parsedOperation.Assemble(value);
        }
        catch (JsonException)
        {
            logger.LogError("Failed to parse configuration");
            return Result<OperationAssembledModel>.Failure(FailedToProcessConfiguration);
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to prepare message for operation {operation}: {message}", operation, ex.Message);
            return Result<OperationAssembledModel>.Failure(FailedToAssembleMessage);
        }
    }

    public async Task<Result<Operation>> Validate(Operation operation)
    {
        try
        {
            BaseOperation parsedOperation = GetOperation(operation);

            var validationResult = await parsedOperation.Validate();

            if (validationResult.IsFailure)
                return Result<Operation>.Failure(ValidationFail, validationResult.Errors);

            operation.Configuration = parsedOperation.ToConfiguration();

            return Result<Operation>.Success(operation);
        }
        catch (InvalidOperationException)
        {
            logger.LogError("[OperationType: {operationType}] Invalid operation type.", operation.Type);
            return Result<Operation>.Failure(InvalidType);
        }
        catch (JsonException ex)
        {
            //TODO: Save invalid configurations ?? 
            logger.LogError(ex, "[OperationType: {operationType}] Failed to parse configuration", operation.Type);
            return Result<Operation>.Failure(ParsingFail);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[OperationType: {operationType}] Unexpected error when parsing configuration.", operation.Type);
            return Result<Operation>.Failure(ParsingFail);
        }
    }

    #region Privates

    private static BaseOperation GetOperation(Operation operation) => operation.Type switch
    {
        OperationType.BooleanValue => operation.AsBooleanOperation(),
        _ => throw new InvalidOperationException("Invalid operation type"),
    };

    #endregion
}
