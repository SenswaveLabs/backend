namespace Senswave.LiveUpdates.Api.Events.Devices;

/// <summary>Sent as <c>deviceOperationsConfigurationUpdate</c>.</summary>
public sealed record DeviceOperationsConfigurationUpdatedLiveEvent(Guid EventId, Guid DeviceId, Guid? OperationId, string Change, DateTime OccurredAtUtc)
{
    public DeviceOperationsConfigurationUpdatedLiveEvent(Guid deviceId, Guid? operationId) : this(Guid.Empty, deviceId, operationId, string.Empty, default) { }
}
