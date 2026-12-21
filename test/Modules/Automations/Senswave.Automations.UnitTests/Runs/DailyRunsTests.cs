using Senswave.Automations.Domain.Runs;
using Xunit;

namespace Senswave.Automations.UnitTests.Runs;

[Trait("Collection", "UnitTests")]
public class DailyRunsTests
{
    private static readonly DateOnly Today = new(2026, 12, 21);

    [Fact]
    public void CountOfTheSameDayIsReturned() =>
        Assert.Equal(5, new DailyRuns(Today, 5).CountOn(Today));

    [Fact]
    public void CountOfAnotherDayIsZero() =>
        Assert.Equal(0, new DailyRuns(Today.AddDays(-1), 5).CountOn(Today));

    [Fact]
    public void CountBeforeTheFirstRunIsZero() =>
        Assert.Equal(0, DailyRuns.None.CountOn(Today));

    [Theory]
    [InlineData(4, false)]
    [InlineData(5, true)]
    [InlineData(6, true)]
    public void LimitIsReachedWhenTheCountOfTodayIsNotBelowIt(int count, bool expected) =>
        Assert.Equal(expected, new DailyRuns(Today, count).IsAtLimit(Today, 5));

    [Fact]
    public void LimitIsNotReachedByTheCountOfAnotherDay() =>
        Assert.False(new DailyRuns(Today.AddDays(-1), 100).IsAtLimit(Today, 5));
}
