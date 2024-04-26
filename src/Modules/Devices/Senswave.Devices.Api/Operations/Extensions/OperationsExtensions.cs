using Senswave.Devices.Api.Operations.Contracts.GetOperations;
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
}