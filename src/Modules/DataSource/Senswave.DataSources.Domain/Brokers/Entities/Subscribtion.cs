using Senswave.Abstractions.Entities;
using Senswave.DataSources.Domain.Brokers.ValueObjects;

namespace Senswave.DataSources.Domain.Brokers.Entities;

public class Subscribtion : AuditableEntity
{
    public Guid ControlId { get; set; }
    public string Topic { get; set; } = string.Empty;

    public Guid BrokerId { get; set; }
    public Broker Broker { get; set; }

    public IList<SubscribtionEvent> Events { get; set; } = new List<SubscribtionEvent>();
}
