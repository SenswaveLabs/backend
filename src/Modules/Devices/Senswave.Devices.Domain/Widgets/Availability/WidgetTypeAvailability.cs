using Senswave.Devices.Domain.Widgets.Enums;

namespace Senswave.Devices.Domain.Widgets.Availability;

public sealed class WidgetTypeAvailability
{
    public WidgetType Type { get; init; }

    public bool IsAvailable => UnavailabilityReasons.Count == 0;

    /// <summary>
    /// Reasons why widget type can not be created for operation. Empty when widget type is available.
    /// </summary>
    public List<Error> UnavailabilityReasons { get; init; } = [];
}
