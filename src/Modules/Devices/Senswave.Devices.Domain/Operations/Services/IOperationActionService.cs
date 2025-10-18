using Senswave.Devices.Domain.Operations.Models;

namespace Senswave.Devices.Domain.Operations.Services;

public interface IOperationActionService
{
    Task<Result<List<Guid>>> ProcessOperationsWithEvent(Guid dataSourceReferenceId, string payload,
        CancellationToken cancellationToken);
    Task<Result<OperationAssembledModel>> AssembleMessageSendToDeviceWithAutomationNotification(Guid operationId, JsonValue value,
        CancellationToken cancellationToken);
    Task<Result<OperationAssembledModel>> AssembleMessageAndSendToDevice(Guid operationId, JsonValue value,
        CancellationToken cancellationToken);
}
