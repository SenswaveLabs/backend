using Senswave.Automations.Domain.Runs;

namespace Senswave.Automations.Domain.Entities;

public class HomeReference : Entity
{
    public Guid OwnerId { get; set; }

    public Guid HomeId { get; set; }

    public DailyRuns DailyRuns { get; set; } = DailyRuns.None;

    public List<Automation> Automations { get; set; } = [];
}
