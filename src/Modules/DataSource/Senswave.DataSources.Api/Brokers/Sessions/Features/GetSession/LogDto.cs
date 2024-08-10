
namespace Senswave.DataSources.Api.Brokers.Sessions.Features.GetSession;

public class LogDto
{
    public Guid Id { get; set; }
    public string EventType { get; set; }
    public string Data { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
