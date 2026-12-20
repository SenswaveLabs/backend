namespace Senswave.TestInfrastructure.Fixtures.Time;

/// <summary>
/// Real time plus an offset that tests can move forward. The clock never moves back, so time that
/// the host already handed out (for example token lifetimes) stays consistent.
/// </summary>
public sealed class TestTimeProvider : TimeProvider
{
    private long _offsetTicks;

    public override DateTimeOffset GetUtcNow() => base.GetUtcNow().AddTicks(Interlocked.Read(ref _offsetTicks));

    /// <summary>Moves the clock forward by <paramref name="by"/>.</summary>
    public void Advance(TimeSpan by)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(by, TimeSpan.Zero);
        Interlocked.Add(ref _offsetTicks, by.Ticks);
    }

    /// <summary>Moves the clock forward to the given time of day on the next UTC day.</summary>
    public void MoveToNextUtcDay(TimeSpan timeOfDay)
    {
        var now = GetUtcNow();
        var target = new DateTimeOffset(now.UtcDateTime.Date.AddDays(1).Add(timeOfDay), TimeSpan.Zero);

        if (target > now)
            Advance(target - now);
    }
}
