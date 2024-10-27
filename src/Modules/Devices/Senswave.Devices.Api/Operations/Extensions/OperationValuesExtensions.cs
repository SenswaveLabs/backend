using Senswave.Devices.Api.Operations.Features.PutOperationValue;
using Senswave.Devices.Application.Operations.Features.PutOperationValue;

namespace Senswave.Devices.Api.Operations.Extensions;

internal static class OperationValuesExtensions
{
    internal static PutOperationValueCommand ToCommand(this PutOperationValueDto dto, Guid userId, Guid operationId) => new()
    {
        Value = dto.Value,
        UserId = userId,
        OperationId = operationId
    };
}
