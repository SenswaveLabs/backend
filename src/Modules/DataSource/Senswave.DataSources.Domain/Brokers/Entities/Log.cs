using Senswave.Abstractions.Entities;
using Senswave.DataSources.Domain.Brokers.Enums;

namespace Senswave.DataSources.Domain.Brokers.Entities;

public class Log : AuditableEntity
{
    public Session Session { get; set; }

    public LogType Type { get; set; } = LogType.Information;
    public string Data { get; set; } = string.Empty;
}
