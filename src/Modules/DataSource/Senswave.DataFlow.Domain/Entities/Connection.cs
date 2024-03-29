using Senswave.Abstractions.Entities;
using Senswave.DataSource.Domain.ValueObjects;

namespace Senswave.DataSource.Domain.Entities;

public class Connection : AuditableEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public BrokerConnection BrokerConnection { get; set; }
    public BrokerCredentials BrokerCredentials { get; set; }
}
