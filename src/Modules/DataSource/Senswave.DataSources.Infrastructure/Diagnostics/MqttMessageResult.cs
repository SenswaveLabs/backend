namespace Senswave.DataSources.Infrastructure.Diagnostics;

public enum MqttMessageResult
{
    /// <summary>The message matched a subscription and was passed on to devices.</summary>
    Accepted,

    /// <summary>The worker dropped the message because the topic sent too fast.</summary>
    RateLimited,

    /// <summary>No subscription matches the topic.</summary>
    Unmatched
}
