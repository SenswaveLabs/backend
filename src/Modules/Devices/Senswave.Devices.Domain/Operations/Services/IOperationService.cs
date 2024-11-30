using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Models;

namespace Senswave.Devices.Domain.Operations.Services;

public interface IOperationService
{
    Task<Result<List<Guid>>> ProcessOperationWithProcessedEvent(Guid dataSourceReferenceId, string payload, CancellationToken cancellationToken);
    Task<Result<OperationAssembledModel>> AssembleMessageAndSendToDevice(Guid operationId, string value, CancellationToken cancellationToken);
    Task<Result<OperationAssembledModel>> AssembleMessageAndSendToDeviceWithProcessedEvent(Guid operationId, string value, CancellationToken cancellationToken);
}
