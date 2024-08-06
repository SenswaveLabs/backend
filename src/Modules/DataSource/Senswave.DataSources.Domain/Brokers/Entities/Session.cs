using Senswave.Abstractions.Entities;

namespace Senswave.DataSources.Domain.Brokers.Entities;

public class Session : AuditableEntity
{
    public Broker Broker { get; set; }

    public IList<Log> Logs { get; set; } = [];

    // TODO: Think this is obsolete ? 
    public bool Finished { get; set; }
}
