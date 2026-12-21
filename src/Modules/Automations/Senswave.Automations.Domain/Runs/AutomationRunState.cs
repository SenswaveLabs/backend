namespace Senswave.Automations.Domain.Runs;

public sealed record AutomationRunState
{
    public static AutomationRunState None => new();

    public DateTime? LastTriggeredAtUtc { get; init; }

    // Not a constructor parameter: EF Core cannot bind a nested complex type to one.
    public DailyRuns Daily { get; init; } = DailyRuns.None;

    public bool IsCoolingDown(DateTime nowUtc, int cooldownSeconds) =>
        CooldownEndsAtUtc(cooldownSeconds) is { } end && end > nowUtc;

    public DateTime? CooldownEndsAtUtc(int cooldownSeconds) => LastTriggeredAtUtc?.AddSeconds(cooldownSeconds);

    public AutomationRunState RegisterRun(DateTime nowUtc) => new()
    {
        LastTriggeredAtUtc = nowUtc,
        Daily = Daily.Register(DateOnly.FromDateTime(nowUtc))
    };
}
