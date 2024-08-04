using Senswave.Abstractions.Entities;
using Senswave.DataSources.Domain.Brokers.Enums;
using System.Text.Json;

namespace Senswave.DataSources.Domain.Brokers.Entities;

public class Log : AuditableEntity
{
    public Session Session { get; set; }

    public ClientEventType Type { get; set; } = ClientEventType.Connected;
    public string Data { get; set; }
}
