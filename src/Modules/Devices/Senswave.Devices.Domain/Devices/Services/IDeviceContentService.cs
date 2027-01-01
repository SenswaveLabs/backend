using Senswave.Devices.Domain.Devices.Models;

namespace Senswave.Devices.Domain.Devices.Services;

public interface IDeviceContentService
{
    Task<Result<RemovedContent>> RemoveOperation(Guid deviceId, Guid operationId, CancellationToken cancellationToken);

    Task<Result<RemovedContent>> RemoveWidget(Guid deviceId, Guid widgetId, CancellationToken cancellationToken);
}
