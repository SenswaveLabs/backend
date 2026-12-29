using MassTransit;
using Senswave.Infrastructure.Diagnostics.Logging;
using System.Diagnostics;

namespace Senswave.Infrastructure.Messaging.Tracking;

internal sealed class RequestTrackingFilter :
    IFilter<SendContext>, IFilter<PublishContext>, IFilter<ConsumeContext>
{
    private const string TraceParent = "traceparent";

    public Task Send(SendContext context, IPipe<SendContext> next)
    {
        AddHeaders(context);
        return next.Send(context);
    }

    public Task Send(PublishContext context, IPipe<PublishContext> next)
    {
        AddHeaders(context);
        return next.Send(context);
    }

    public async Task Send(ConsumeContext context, IPipe<ConsumeContext> next)
    {
        using var activity = ContinueTrace(context);

        if (context.Headers.Get<string>(RequestTracking.HeaderName) is { } requestId)
            Activity.Current?.SetBaggage(RequestTracking.BaggageName, requestId);

        if (context.Headers.Get<string>(RequestTracking.UserHeaderName) is { } userId)
            Activity.Current?.SetCurrentUser(userId);

        await next.Send(context);
    }

    public void Probe(ProbeContext context) => context.CreateFilterScope("requestTracking");

    // MassTransit continues only sampled traces. For the others a plain Activity carries the ids. It is
    // never exported, so it must not stand between the spans of a trace that is.
    private static Activity? ContinueTrace(ConsumeContext context)
    {
        if (!ActivityContext.TryParse(context.Headers.Get<string>(TraceParent), null, out var parent) ||
            Activity.Current?.TraceId == parent.TraceId)
        {
            return null;
        }

        return new Activity("consume")
            .SetParentId(parent.TraceId, parent.SpanId, parent.TraceFlags)
            .Start();
    }

    private static void AddHeaders(SendContext context)
    {
        if (Activity.Current is not { } activity)
            return;

        context.Headers.Set(TraceParent, activity.Id);

        if (activity.GetBaggageItem(RequestTracking.BaggageName) is { } requestId)
            context.Headers.Set(RequestTracking.HeaderName, requestId);

        if (activity.GetCurrentUser() is { } userId)
            context.Headers.Set(RequestTracking.UserHeaderName, userId);
    }
}
