namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// Waits for a condition with a deadline. The place that waits for a condition. Tests never call <see cref="Task.Delay(TimeSpan)"/> for that;
/// only this class and <c>RateLimitHandler</c> (which honours <c>Retry-After</c>) call it.
/// </summary>
public static class Poll
{
    private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(500);

    public static async Task<T> Until<T>(Func<Task<T?>> probe, TimeSpan timeout, string what) where T : class
    {
        var deadline = DateTime.UtcNow + timeout;
        while (true)
        {
            var value = await probe();
            if (value is not null)
                return value;
            if (DateTime.UtcNow >= deadline)
                throw new TimeoutException($"Timed out after {timeout.TotalSeconds:0} s waiting for {what}.");
            await Task.Delay(Interval);
        }
    }

    public static Task Until(Func<Task<bool>> condition, TimeSpan timeout, string what) =>
        Until<object>(async () => await condition() ? new object() : null, timeout, what);
}
