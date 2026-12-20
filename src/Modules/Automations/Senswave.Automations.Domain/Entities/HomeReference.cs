namespace Senswave.Automations.Domain.Entities;

public class HomeReference : Entity
{
    public Guid OwnerId { get; set; }

    public Guid HomeId { get; set; }

    /// <summary>The UTC day that <see cref="RunsToday"/> counts.</summary>
    public DateOnly? RunsDayUtc { get; set; }

    public int RunsToday { get; set; }

    public List<Automation> Automations { get; set; } = [];
}
