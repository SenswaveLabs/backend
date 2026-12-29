using System.Diagnostics;

namespace Senswave.Infrastructure.Diagnostics.Logging;

public static class RequestTracking
{
    public const string BaggageName = "CorrelationId";
    public const string HeaderName = "X-Correlation-Id";
    public const string UserPropertyName = "CurrentUserId";
    public const string UserHeaderName = "X-Current-User-Id";

    // Not baggage: .NET sends baggage with every outgoing HTTP call, also to external services.
    public static void SetCurrentUser(this Activity activity, string userId) =>
        activity.SetCustomProperty(UserPropertyName, userId);

    public static string? GetCurrentUser(this Activity activity)
    {
        for (var current = activity; current is not null; current = current.Parent)
        {
            if (current.GetCustomProperty(UserPropertyName) is string userId)
                return userId;
        }

        return null;
    }
}
