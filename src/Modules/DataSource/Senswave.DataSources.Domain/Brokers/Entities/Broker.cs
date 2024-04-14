using Senswave.Abstractions.Entities;
using Senswave.DataSources.Domain.Brokers.ValueObjects;

namespace Senswave.DataSources.Domain.Brokers.Entities;

public class Broker : AuditableEntity
{
    public string OwnerId { get; set; } = string.Empty;

    public string Name { get; set; }
    public string Description { get; set; }
    public BrokerInfo BrokerInfo { get; set; }
    public BrokerCredentials BrokerCredentials { get; set; }

    public IList<Subscribtion> Subscribtions { get; set; } = [];
}
