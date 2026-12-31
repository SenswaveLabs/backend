using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Domain.Operations.Entities;

/// <summary>
/// A data point (subscription in the DataSources module) that a device uses. The id is the id of the
/// subscription, so the primary key guarantees that only one device uses a data point.
/// </summary>
public class DataPoint : Entity
{
    public Guid? DeviceId { get; set; }

    public Device? Device { get; set; }

    public List<Operation> Operations { get; set; } = [];
}
