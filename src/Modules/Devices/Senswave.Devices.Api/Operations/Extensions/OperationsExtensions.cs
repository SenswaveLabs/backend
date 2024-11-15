using Senswave.Abstractions.Commands;
using Senswave.Devices.Api.Operations.Features.GetOperation;
using Senswave.Devices.Api.Operations.Features.GetOperations;
using Senswave.Devices.Api.Operations.Features.PatchOperation;
using Senswave.Devices.Api.Operations.Features.PostOperation;
using Senswave.Devices.Application.Operations.Extensions;
using Senswave.Devices.Application.Operations.Features.GetOperation;
using Senswave.Devices.Application.Operations.Features.PatchOperation;
using Senswave.Devices.Application.Operations.Features.PostOperation;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;


namespace Senswave.Devices.Api.Operations.Extensions;

internal static class OperationsExtensions
{
    public static GetOperationDto ToListItemDto(this Operation operation)
        => new()
        {
            Id = operation.Id,
            Name = operation.Name,
            OperationType = operation.OperationType.FromOperationType()
        };

    public static OperationDetailsDto ToDetailDto(this ExtendedOperation extendedOperation)
    {
        var operation = extendedOperation.Operation;
        var topic = extendedOperation.Topic;

        var lastValue = operation.OperationValues.Any() ?
            operation.OperationValues.MaxBy(x => x.ProcessedAtUtc) : null;

        var operationDetails = new OperationDetailsDto()
        {
            Id = operation.Id,
            IsJsonMatch = operation.IsJsonMatch,
            Name = operation.Name,
            OperationConfiguration = operation.OperationConfiguration,
            OperationType = extendedOperation.Operation.OperationType.FromOperationType(),
            Topic = topic
        };

        if (lastValue != null)
        {
            operationDetails.Value = lastValue.Value;
            operationDetails.ProcessedAtUtc = lastValue.ProcessedAtUtc;
        }

        return operationDetails;
    }

    public static PostOperationCommand ToCommand(this PostOperationDto dto, Guid ownerId) => new()
    {
        DeviceId = dto.DeviceId,
        IsJsonMatch = dto.IsJsonMatch,
        Name = dto.Name,
        OperationConfiguration = dto.OperationConfiguration,
        OwnerId = ownerId,
        Topic = dto.Topic,
        Type = dto.OperationType.ToOperationType()
    };

    public static PatchOperationCommand ToCommand(this PatchOperationDto dto, Guid operationId, Guid ownerId) => new()
    {
        OwnerId = ownerId,
        DeviceId = dto.DeviceId,
        OperationId = operationId,

        IsJsonMatch = dto.IsJsonMatch,
        Name = dto.Name,
        OperationConfiguration = dto.OperationConfiguration,
        Topic = dto.Topic
    };
}