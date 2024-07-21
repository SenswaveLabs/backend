using Senswave.Abstractions.Entities;
using Senswave.DataSources.Domain.Brokers.Enums;

namespace Senswave.DataSources.Domain.Brokers.Entities;

public class Connection : AuditableEntity
{
    public Guid BrokerId { get; set; }
    public Broker Broker { get; set; }

    public ConnectionStatus Status { get; set; } = ConnectionStatus.NotStarted;
    public IList<Session> Sessions { get; set; } = [];
}
