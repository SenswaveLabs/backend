namespace Senswave.Devices.Domain.Operations.Models;

/// <summary>
/// What was deleted or changed together with an operation.
/// </summary>
public class DeletedOperationModel
{
    public Guid DeviceId { get; set; } = Guid.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;

    public OperationIdentityModel Operation { get; set; } = new();

    public List<Guid> DeletedWidgetIds { get; set; } = [];

    public List<Guid> ChangedDashboardIds { get; set; } = [];

    /// <summary>
    /// True when the tile or the presence of the device stopped using the operation.
    /// </summary>
    public bool DeviceChanged { get; set; } = false;
}
