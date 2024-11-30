namespace Senswave.LiveUpdates.Api.Services;

public interface IDevicesUpdateService
{
    Task UpdateDeviceTile(Guid deviceId);
    Task UpdateWidgets(Guid deviceId, List<Guid> widgets);
}
