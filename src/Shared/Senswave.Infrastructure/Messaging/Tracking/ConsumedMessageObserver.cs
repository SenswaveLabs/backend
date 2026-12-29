using MassTransit;

namespace Senswave.Infrastructure.Messaging.Tracking;

internal sealed class ConsumedMessageObserver(ILoggerFactory loggerFactory) : IReceiveObserver
{
    // MassTransit's own consumers receive the answers to our requests.
    private const string LibraryNamespace = "MassTransit.";

    public Task PreReceive(ReceiveContext context) => Task.CompletedTask;

    public Task PostReceive(ReceiveContext context) => Task.CompletedTask;

    public Task ReceiveFault(ReceiveContext context, Exception exception) => Task.CompletedTask;

    public Task PostConsume<T>(ConsumeContext<T> context, TimeSpan duration, string consumerType) where T : class
    {
        if (!consumerType.StartsWith(LibraryNamespace, StringComparison.Ordinal))
        {
            // The logger of the consumer gives the row its module, and its level can be set per class.
            loggerFactory.CreateLogger(consumerType).LogInformation(
                "[MessageType: {MessageType}] [ElapsedMilliseconds: {ElapsedMilliseconds}] Message consumed.",
                typeof(T).Name,
                (long)duration.TotalMilliseconds);
        }

        return Task.CompletedTask;
    }

    public Task ConsumeFault<T>(ConsumeContext<T> context, TimeSpan duration, string consumerType, Exception exception) where T : class
    {
        if (!consumerType.StartsWith(LibraryNamespace, StringComparison.Ordinal))
        {
            loggerFactory.CreateLogger(consumerType).LogError(exception,
                "[MessageType: {MessageType}] [ElapsedMilliseconds: {ElapsedMilliseconds}] Message failed.",
                typeof(T).Name,
                (long)duration.TotalMilliseconds);
        }

        return Task.CompletedTask;
    }
}
