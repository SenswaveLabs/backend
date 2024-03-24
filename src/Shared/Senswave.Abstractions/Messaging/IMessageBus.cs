namespace Senswave.Abstractions.Messaging;

public interface IMessageBus
{
    Task Publish<T>(T data, CancellationToken cancellationToken = default) where T : class;
}
