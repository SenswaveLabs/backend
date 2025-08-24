using Senswave.Devices.Domain.Operations.Models;

namespace Senswave.Devices.Domain.Operations.Services;

public interface IOperationActionService
{
    Task<Result<List<Guid>>> ProcessOperationsWithEvent(Guid dataSourceReferenceId, string payload, CancellationToken cancellationToken);
    Task<Result<OperationAssembledModel>> AssembleMessageAndSendToDeviceWithEvent(Guid operationId, JsonValue value, CancellationToken cancellationToken);
}
