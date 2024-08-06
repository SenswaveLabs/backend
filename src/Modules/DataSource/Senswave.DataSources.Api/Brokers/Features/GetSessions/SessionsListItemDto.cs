
namespace Senswave.DataSources.Api.Brokers.Features.GetSessions;

public class SessionsListItemDto
{
    public Guid Id { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public bool Finished { get; set; }
}
