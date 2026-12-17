namespace Senswave.Devices.Application.Operations.Features.GetDataPoints;

public class DataPoint
{
    public Guid DataSourceReferenceId { get; set; } = Guid.Empty;

    public string Topic { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public DataPointUsage Usage { get; set; }

    /// <summary>
    /// Operations of the requested device that use the data point. Operations of other devices are never listed.
    /// </summary>
    public List<Guid> OperationIds { get; set; } = [];
}
