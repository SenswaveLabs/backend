namespace Senswave.Integration.DataTransfer.DataSourceState;

public class DataSourceStateEvent
{
    public Guid EventId { get; set; } = Guid.NewGuid();
    public Guid DataSourceId { get; set; }
    public Guid OwnerId { get; set; }
    public string State { get; set; } = string.Empty;
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
}
