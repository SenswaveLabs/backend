using Senswave.Abstractions.Resulting;

namespace Senswave.Devices.Domain.Operations.Services;

public interface IOperationService
{
    Task<Result> ProcessMessageWithProcessedEvent(Guid dataSourceReferenceId, string payload, CancellationToken cancellationToken);
    Task<Result<string>> AssembleMessageAndSendToDevice(Guid operationId, string value, CancellationToken cancellationToken);
    Task<Result<string>> AssembleMessageAndSendToDeviceWithProcessedEvent(Guid operationId, string value, CancellationToken cancellationToken);
}
