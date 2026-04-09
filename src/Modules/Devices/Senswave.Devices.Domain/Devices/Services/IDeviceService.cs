using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;

namespace Senswave.Devices.Domain.Devices.Services;

public interface IDeviceService
{
    /// <summary>
    /// Checks if device is connected with service linked by operationId.
    /// </summary>
    /// <param name="operationId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Result> IsDevicePresentByOperationId(Guid operationId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if device is connected with service linked by widgetId.
    /// </summary>
    /// <param name="widgetId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Result> IsDevicePresentByWidgetId(Guid widgetId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if device is connected with service.
    /// </summary>
    /// <param name="deviceId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Result> IsDevicePresent(Guid deviceId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns displayable model for frontend.
    /// </summary>
    /// <param name="device"></param>
    /// <returns></returns>
    Task<Result<DisplayDeviceModel>> Interpret(Guid deviceId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns displayable model for frontend.
    /// </summary>
    /// <param name="device"></param>
    /// <returns></returns>
    Task<DisplayDeviceModel> Interpret(Device device);

    /// <summary>
    /// Assembles value to send based on device configuration. This is used when sending command to device.
    /// </summary>
    /// <param name="deviceId"></param>
    /// <param name="value"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Result<JsonValue>> Assemble(Guid deviceId, JsonValue value, CancellationToken cancellationToken);
}
