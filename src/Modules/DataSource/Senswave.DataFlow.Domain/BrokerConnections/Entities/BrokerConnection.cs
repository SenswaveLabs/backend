using Senswave.Abstractions.Entities;
using Senswave.DataSource.Domain.Connections.ValueObjects;

namespace Senswave.DataSource.Domain.Connections.Entities;

public class BrokerConnection : AuditableEntity
{
    public string OwnerId { get; set; }

    public string Name { get; set; }
    public string Description { get; set; }
    public BrokerInfo BrokerInfo { get; set; }
    public BrokerCredentials BrokerCredentials { get; set; }
}
