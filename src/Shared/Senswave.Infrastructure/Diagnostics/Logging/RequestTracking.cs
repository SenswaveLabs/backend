namespace Senswave.Infrastructure.Diagnostics.Logging;

public static class RequestTracking
{
    public const string BaggageName = "CorrelationId";
    public const string HeaderName = "X-Correlation-Id";
}
