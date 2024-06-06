using Senswave.Abstractions.Commands;
using Senswave.Devices.Api.Operations.Contracts.GetOperation;
using Senswave.Devices.Api.Operations.Contracts.GetOperations;
using Senswave.Devices.Api.Operations.Contracts.PatchOperation;
using Senswave.Devices.Api.Operations.Contracts.PostOperation;
using Senswave.Devices.Application.Operations.Features.GetOperation;
using Senswave.Devices.Application.Operations.Features.PatchOperation;
using Senswave.Devices.Application.Operations.Features.PostOperation;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Entities;


namespace Senswave.Devices.Api.Operations.Extensions;

internal static class OperationsExtensions
{
    public static GetOperationDto ToListItemDto(this Operation operation)
        => new()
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

    public static PostOperationCommand? ToCommand(this PostOperationDto dto, Guid ownerId)
    {
        var command = new PostOperationCommand
        {
            DeviceId = dto.DeviceId,
            IsJsonMatch = dto.IsJsonMatch,
            Name = dto.Name,
            OperationConfiguration = dto.OperationConfiguration,
            OwnerId = ownerId,
            Topic = dto.Topic,
        };
        
        OperationType type;
        try
        {
            //TODO: Make switch case for this and when it doesn't match return InvalidOperation then in validator return error
            type = (OperationType)Enum.Parse(typeof(OperationType), dto.OperationType);
        }
        catch
        {
            return null;
        }

        command.Type = type;
        return command;
    }

    public static PatchOperationCommand ToCommand(this PatchOperationDto dto, Guid operationId, Guid ownerId)
    {
        var command = new PatchOperationCommand
        {
            OwnerId = ownerId,
            DeviceId = dto.DeviceId,
            OperationId = operationId,

            IsJsonMatch = dto.IsJsonMatch,
            Name = dto.Name,
            OperationConfiguration = dto.OperationConfiguration,
            Type = null,
            Topic = dto.Topic
        };

        try
        {
            command.Type = (OperationType)Enum.Parse(typeof(OperationType), dto.OperationType);
        }
        catch {}

        return command;
    }
    
}