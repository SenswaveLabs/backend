using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Operations.Services;

public class OperationService(ILogger<IOperationService> logger) : IOperationService
{
    #region Errors

    private static readonly Error FailedToValidateJsonConfiguration = Error.Failure("FailedToValidateJsonConfiguration", "Failed to validate json configuration.");
    private static readonly Error FailedToValidateConfiguration = Error.Failure("FailedToValidateConfiguration", "Failed to validate configuration.");

    private static readonly Error FailedToProcessJsonPayload = Error.Failure("FailedToProcessJsonPayload", "When processing payload, json error occured.");
    private static readonly Error FailedToProcessPayload = Error.ServerError("FailedToProcessPayload", "Unexpected error occured when processing payload.");

    private static readonly Error FailedToCreateJsonPayload = Error.Failure("FailedToCreateJsonPayload", "When creating payload, json error occured.");
    private static readonly Error FailedToCreatePayload = Error.Failure("FailedToCreatePayload", "Unexpected error occured when processed payload.");

    #endregion

    public Result<OperationValue> ProcessPayload(Operation operation, string payload)
    {
        try
        {
            return operation.ToOperationImplementation()
                .ProcessPayload(payload);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "[Operation: {operationId}] Failed to process payload when processing json.", operation.Id);
            return Result<OperationValue>.Failure(FailedToProcessJsonPayload);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Operation: {operationId}] Failed to process payload.", operation.Id);
            return Result<OperationValue>.Failure(FailedToProcessPayload);
        }
    }

    public Result<OperationAssembledModel> CreatePayload(Operation operation, JsonNode value)
    {
        try
        {
            return operation.ToOperationImplementation()
                .CreatePayload(value);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "[Operation: {operationId}] Failed to create json payload", operation.Id);
            return Result<OperationAssembledModel>.Failure(FailedToCreateJsonPayload);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Operation: {operationId}] Failed to create payload.", operation.Id);
            return Result<OperationAssembledModel>.Failure(FailedToCreatePayload);
        }
    }

    public async Task<Result<Operation>> ValidateConfiguration(Operation operation)
    {
        try
        {
            var validationResult = await operation
                .ToOperationImplementation()
                .ValidateConfiguration();

            if (validationResult.IsFailure)
                return Result<Operation>.Failure(FailedToValidateConfiguration, validationResult.Errors);

            operation.Configuration = validationResult.Data;

            return Result<Operation>.Success(operation);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "[Operation: {operationId}][OperationType: {operationType}] Failed to validate json configuration.", operation.Id, operation.Type);
            return Result<Operation>.Failure(FailedToValidateJsonConfiguration);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Operation: {operationId}][OperationType: {operationType}] Failed to validate configuration.", operation.Id, operation.Type);
            return Result<Operation>.Failure(FailedToValidateConfiguration);
        }
    }
}
