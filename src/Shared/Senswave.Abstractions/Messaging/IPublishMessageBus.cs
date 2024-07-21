namespace Senswave.Abstractions.Messaging;

public interface IPublishMessageBus
{
    Task Publish<T>(T data, CancellationToken cancellationToken = default) where T : class;
}
