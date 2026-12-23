namespace Senswave.Devices.Application.Diagnostics;

/// <summary>
/// Where a value sent to a device comes from. Every new endpoint or consumer that sends a value to
/// a device adds a value here and records <see cref="DevicesMetrics.RecordAction"/>.
/// </summary>
public enum DeviceActionSource
{
    Tile,
    Widget,
    Automation
}
