using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Operations.Services;

public interface IOperationService
{
    Task<Result<Operation>> ValidateConfiguration(Operation operation);
    Result<OperationValue> ProcessPayload(Operation operation, string payload);
    Result<OperationAssembledModel> CreatePayload(Operation operation, JsonNode value);
}
