using Senswave.Devices.Api.Operations.Contracts.GetOperation;
using Senswave.Devices.Api.Operations.Contracts.GetOperations;
using Senswave.Devices.Api.Operations.Contracts.PostOperation;
using Senswave.Devices.Application.Operations.Features.GetOperation;
using Senswave.Devices.Application.Operations.Features.PostOperation;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Api.Operations.Extensions;

namespace Senswave.Devices.Api.Operations.Extensions;

internal static class OperationsExtensions
{
    public static OperationDto ToListItemDto(this Operation operation) => new()
    {
        Id = operation.Id,
        Name = operation.Name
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
            OperationType = Enum.GetName(typeof(OperationType), operation.OperationType)!,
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
}