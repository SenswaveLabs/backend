using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Events;

namespace Senswave.DataSources.BrokerConnection.Features.Terminate;

public class TerminateHandler(ILogger<TerminateHandler> logger) : IModuleEventHandler<TerminateEvent>
{
    public async Task Handle(TerminateEvent notification, CancellationToken cancellationToken)
    {
        if (notification.Client is null)
        {
            logger.LogWarning("[BrokerId: {brokerId}][SessionId: {sessionId}] Client is null, cannot terminate session.",
                notification.Client?.BrokerId,
                notification.Client?.SessionId);
            return;
        }

        logger.LogInformation("[BrokerId: {brokerId}][SessionId: {sessionId}] Terminating session.",
            notification.Client.BrokerId,
            notification.Client.SessionId);

        await notification.Client.Stop(cancellationToken);
        await Task.Delay(60000, CancellationToken.None);
        await notification.Client.Stop(CancellationToken.None);
        notification.Client.Dispose();

        logger.LogInformation("[BrokerId: {brokerId}][SessionId: {sessionId}] Session terminated.",
            notification.Client.BrokerId,
            notification.Client.SessionId);
    }
}
