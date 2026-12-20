using MassTransit.Testing;
using Senswave.TestInfrastructure.Helpers;

namespace Senswave.TestInfrastructure.Extensions;

public static class TestHarrnessExtensions
{
    public static bool IsMessageInSystem<T>(this ITestHarness testHarrness) where T : class =>
        testHarrness.Sent.Select<T>().Any() ||
        testHarrness.Published.Select<T>().Any() ||
        testHarrness.Consumed.Select<T>().Any();

    /// <summary>Waits until a <typeparamref name="T"/> message was consumed.</summary>
    public static Task WaitForConsumed<T>(this ITestHarness testHarrness) where T : class
        => Wait.Until(() => testHarrness.Consumed.Select<T>().Any(), $"{typeof(T).Name} to be consumed");

    /// <summary>Waits until a <typeparamref name="T"/> message was published.</summary>
    public static Task WaitForPublished<T>(this ITestHarness testHarrness) where T : class
        => Wait.Until(() => testHarrness.Published.Select<T>().Any(), $"{typeof(T).Name} to be published");

    /// <summary>Waits until a <typeparamref name="T"/> message was sent, published or consumed.</summary>
    public static Task WaitForInSystem<T>(this ITestHarness testHarrness) where T : class
        => Wait.Until(testHarrness.IsMessageInSystem<T>, $"{typeof(T).Name} to be sent, published or consumed");

    /// <summary>Waits until a published <typeparamref name="T"/> message matches the predicate and returns it.</summary>
    public static async Task<T> WaitForPublished<T>(this ITestHarness testHarrness, Func<T, bool> predicate) where T : class
    {
        await Wait.Until(
            () => testHarrness.Published.Select<T>().Any(x => predicate(x.Context.Message)),
            $"matching {typeof(T).Name} to be published");

        return testHarrness.Published.Select<T>().Select(x => x.Context.Message).First(predicate);
    }
}
