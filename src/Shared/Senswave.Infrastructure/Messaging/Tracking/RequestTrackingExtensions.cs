using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace Senswave.Infrastructure.Messaging.Tracking;

public static class RequestTrackingExtensions
{
    public static void UseRequestTracking(this IBusFactoryConfigurator config, IRegistrationContext context)
    {
        var filter = new RequestTrackingFilter();

        config.ConfigureSend(send => send.UseFilter(filter));
        config.ConfigurePublish(publish => publish.UseFilter(filter));
        config.UseFilter<ConsumeContext>(filter);
        config.ConnectReceiveObserver(new ConsumedMessageObserver(context.GetRequiredService<ILoggerFactory>()));
    }
}
