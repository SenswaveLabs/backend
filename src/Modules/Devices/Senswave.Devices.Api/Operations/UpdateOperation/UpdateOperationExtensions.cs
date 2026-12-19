using Senswave.Devices.Application.Operations.Features.UpdateOperation;

namespace Senswave.Devices.Api.Operations.UpdateOperation;

internal static class UpdateOperationExtensions
{
    internal static UpdateOperationCommand ToCommand(this UpdateOperationRequest request, Guid userId, Guid operationId) => new()
    {
        UserId = userId,
        OperationId = operationId,
        Name = request.Name,
        DataReferenceId = request.DataReferenceId,
        IsJson = request.IsJson,
        JsonNames = request.JsonNames,
        SaveOnUserAction = request.SaveOnUserAction
    };
}
