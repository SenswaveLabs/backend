namespace Senswave.Automations.Domain.Runs;

/// <summary>
/// How many runs happened on one UTC day. The count is never reset: it is valid only for
/// <see cref="DayUtc"/>, so read it through <see cref="CountOn"/>.
/// </summary>
public sealed record DailyRuns(DateOnly? DayUtc, int Count)
{
    public static DailyRuns None => new(null, 0);

    public int CountOn(DateOnly todayUtc) => DayUtc == todayUtc ? Count : 0;

    public bool IsAtLimit(DateOnly todayUtc, int limit) => CountOn(todayUtc) >= limit;

    public DailyRuns Register(DateOnly todayUtc) => new(todayUtc, CountOn(todayUtc) + 1);
}
