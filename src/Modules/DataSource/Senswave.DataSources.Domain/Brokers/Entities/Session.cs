using Senswave.Abstractions.Entities;

namespace Senswave.DataSources.Domain.Brokers.Entities;

public class Session : AuditableEntity
{
    public Connection Connection { get; set; }

    public IList<Log> Logs { get; set; } = [];
    public bool Finished { get; set; }
}
