using Senswave.Abstractions.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;

namespace Senswave.DataSources.Domain.Brokers.Sessions.Entities;

public class Session : AuditableEntity
{
    public Broker Broker { get; set; }

    public IList<Log> Logs { get; set; } = [];

    // TODO: Think this is obsolete ? 
    public bool Finished { get; set; }
}
