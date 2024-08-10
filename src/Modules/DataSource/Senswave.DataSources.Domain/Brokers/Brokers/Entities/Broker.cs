using Senswave.Abstractions.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.ValueObjects;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;

namespace Senswave.DataSources.Domain.Brokers.Brokers.Entities;

public class Broker : AuditableEntity
{
    public Guid OwnerId { get; set; } = Guid.Empty;

    public IList<Subscribtion> Subscribtions { get; set; } = [];
    public IList<Session> Sessions { get; set; } = [];

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public BrokerInfo BrokerInfo { get; set; } = new();
}
