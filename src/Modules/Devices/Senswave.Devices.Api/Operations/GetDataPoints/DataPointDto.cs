namespace Senswave.Devices.Api.Operations.GetDataPoints;

public class DataPointDto
{
    public Guid DataSourceReferenceId { get; set; } = Guid.Empty;

    public string Topic { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public string Usage { get; set; } = string.Empty;

    public List<Guid> OperationIds { get; set; } = [];
}
