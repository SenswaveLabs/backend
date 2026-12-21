namespace Senswave.Automations.Domain.Runs;

/// <summary>
/// When an automation last ran and how often it ran today. Only runs change it, with atomic
/// updates in the database; an edit of the automation never writes it.
/// </summary>
public sealed record AutomationRunState
{
    public static AutomationRunState None => new();

    public DateTime? LastTriggeredAtUtc { get; init; }

    // Not a constructor parameter: EF Core cannot bind a nested complex type to one.
    public DailyRuns Daily { get; init; } = DailyRuns.None;

    public bool IsCoolingDown(DateTime nowUtc, int cooldownSeconds) =>
        LastTriggeredAtUtc is { } last && last > nowUtc.AddSeconds(-cooldownSeconds);
}
