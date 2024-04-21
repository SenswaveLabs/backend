using Senswave.Abstractions.Entities;
using Senswave.DataSources.Domain.Brokers.ValueObjects;

namespace Senswave.DataSources.Domain.Brokers.Entities;

public class Subscribtion : AuditableEntity
{
    public Broker Broker { get; set; }
    public string Topic { get; set; } = string.Empty;
    public IList<SubscribtionEvent> Events { get; set; } = [];
}
