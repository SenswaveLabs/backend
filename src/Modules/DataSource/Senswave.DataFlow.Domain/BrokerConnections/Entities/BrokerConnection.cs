using Senswave.Abstractions.Entities;
using Senswave.DataSources.Domain.BrokerConnections.ValueObjects;

namespace Senswave.DataSources.Domain.BrokerConnections.Entities;

public class BrokerConnection : AuditableEntity
{
    public string OwnerId { get; set; }

    public string Name { get; set; }
    public string Description { get; set; }
    public BrokerInfo BrokerInfo { get; set; }
    public BrokerCredentials BrokerCredentials { get; set; }
}
