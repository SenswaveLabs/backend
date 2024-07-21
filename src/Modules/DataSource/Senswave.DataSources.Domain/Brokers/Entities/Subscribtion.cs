using Senswave.Abstractions.Entities;

namespace Senswave.DataSources.Domain.Brokers.Entities;

public class Subscribtion : AuditableEntity
{
    public Broker Broker { get; set; }

    public string Topic { get; set; } = string.Empty;
}
