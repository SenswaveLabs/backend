using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Operations.Services;

public interface IOperationService
{
    Task<Result<Operation>> Validate(Operation operation);
    Result<OperationValue> ProcessMessage(Operation operation, string payload);
    Result<OperationAssembledModel> AssembleMessage(Operation operation, JsonNode value);
}
