using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Operations.Types;

public interface IOperation
{
    Guid DeviceId { get; }

    Guid DataReferenceId { get; }

    string Name { get; }

    OperationType Type { get; }

    BaseOperationConfiguration Configuration { get; }

    Result<OperationAssembledModel> CreatePayload(JsonNode value);

    Result<OperationValue> ProcessPayload(string payload);

    Task<Result> Validate(CancellationToken cancellationToken = default);

    Task<Result> IsValueCompliant(JsonNode value);

    Operation ToOperation();
}