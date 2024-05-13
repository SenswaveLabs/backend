using Senswave.Devices.Api.Operations.Contracts.GetOperation;
using Senswave.Devices.Api.Operations.Contracts.GetOperations;
using Senswave.Devices.Api.Operations.Contracts.PostOperation;
using Senswave.Devices.Application.Operations.Features.PostOperation;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Entities;


namespace Senswave.Devices.Api.Operations.Extensions;

internal static class OperationsExtensions
{
    public static OperationDto ToListItemDto(this Operation operation, Guid homeId)
    {
        var operationDto = new OperationDto
        {
            Id = operation.Id,
            Name = operation.Name,
            HomeId = homeId
        };
        return operationDto;
    }

    public static OperationDetailsDto ToDetailDto(this Operation operation)
    {
        var lastValue = operation.OperationValues.Any() ? 
            operation.OperationValues.MaxBy(x => x.ProcessedAtUtc) : null;

        var operationDetails = new OperationDetailsDto()
        {
            Id = operation.Id,
            HomeId = operation.HomeId,
            IsJsonMatch = operation.IsJsonMatch,
            Name = operation.Name,
            OperationConfiguration = operation.OperationConfiguration,
            OperationType = Enum.GetName(typeof(OperationType), operation.OperationType)!,
            TopicId = operation.DataReferenceId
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
            HomeId = dto.HomeId,
            IsJsonMatch = dto.IsJsonMatch,
            Name = dto.Name,
            OperationConfiguration = dto.OperationConfiguration,
            OwnerId = ownerId,
            Topic = dto.Topic,
        };
        
        OperationType type;
        try
        {
            type = (OperationType)Enum.Parse(typeof(OperationType), dto.OperationType);
        }
        catch (Exception ex)
        {
            return null;
        }

        command.Type = type;
        return command;
    }
    
}