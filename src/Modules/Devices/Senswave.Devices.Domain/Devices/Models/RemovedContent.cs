namespace Senswave.Devices.Domain.Devices.Models;

public sealed record RemovedContent(List<Guid> WidgetIds, List<Guid> ChangedDashboardIds, bool DeviceReset);
