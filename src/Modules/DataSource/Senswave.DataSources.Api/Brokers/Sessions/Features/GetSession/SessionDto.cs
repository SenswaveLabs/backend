namespace Senswave.DataSources.Api.Brokers.Sessions.Features.GetSession;

public record SessionDto
{
    public Guid Id { get; set; } = Guid.Empty;

    public IEnumerable<LogDto> Logs { get; set; } = [];

    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }

}
