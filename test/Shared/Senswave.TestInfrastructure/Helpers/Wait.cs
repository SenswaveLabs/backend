namespace Senswave.TestInfrastructure.Helpers;

/// <summary>
/// Polls a condition until it holds or a timeout cancels the wait.
/// Use it instead of fixed <see cref="Task.Delay(int)"/> calls in end tests: the test continues
/// as soon as the condition holds, and fails with a clear message when it never does.
/// </summary>
public static class Wait
{
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(10);
    public static readonly TimeSpan DefaultInterval = TimeSpan.FromMilliseconds(50);

    /// <summary>Waits until <paramref name="condition"/> returns true.</summary>
    public static Task Until(
        Func<bool> condition,
        string because,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default)
        => Until(_ => Task.FromResult(condition()), because, timeout, cancellationToken);

    /// <summary>Waits until <paramref name="condition"/> returns true.</summary>
    public static async Task Until(
        Func<CancellationToken, Task<bool>> condition,
        string because,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default)
        => await For(async token => await condition(token) ? true : (bool?)null, because, timeout, cancellationToken);

    /// <summary>Waits until <paramref name="probe"/> returns a non-null value and returns it.</summary>
    public static async Task<T> For<T>(
        Func<CancellationToken, Task<T?>> probe,
        string because,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default)
    {
        var limit = timeout ?? DefaultTimeout;
        using var timeoutSource = new CancellationTokenSource(limit);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(timeoutSource.Token, cancellationToken);

        try
        {
            while (true)
            {
                var value = await probe(linked.Token);
                if (value is not null)
                    return value;

                await Task.Delay(DefaultInterval, linked.Token);
            }
        }
        catch (OperationCanceledException) when (timeoutSource.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            throw new Xunit.Sdk.XunitException($"Timed out after {limit.TotalSeconds:0.#}s waiting for: {because}");
        }
    }

    /// <summary>
    /// Asserts that <paramref name="condition"/> stays false for the whole <paramref name="window"/>.
    /// Use it for "nothing happened" checks; it fails as soon as the condition becomes true.
    /// </summary>
    public static async Task Never(
        Func<bool> condition,
        string because,
        TimeSpan window,
        CancellationToken cancellationToken = default)
    {
        using var windowSource = new CancellationTokenSource(window);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(windowSource.Token, cancellationToken);

        try
        {
            while (true)
            {
                if (condition())
                    throw new Xunit.Sdk.XunitException($"Expected it to never happen, but it did: {because}");

                await Task.Delay(DefaultInterval, linked.Token);
            }
        }
        catch (OperationCanceledException) when (windowSource.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            // Window elapsed without the condition becoming true.
        }
    }
}
