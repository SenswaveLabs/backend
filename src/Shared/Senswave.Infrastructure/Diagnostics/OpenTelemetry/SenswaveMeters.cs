namespace Senswave.Infrastructure.Diagnostics.OpenTelemetry;

public static class SenswaveMeters
{
    public const string Users = "Senswave.Users";

    public const string Devices = "Senswave.Devices";

    public const string Homes = "Senswave.Homes";

    public const string Automations = "Senswave.Automations";

    public const string DataSources = "Senswave.DataSources";

    public const string BrokerConnection = "Senswave.DataSources.BrokerConnection";

    public const string LiveUpdates = "Senswave.LiveUpdate";

    /// <summary>
    /// Bucket bounds in seconds for durations of our own work. The SDK default suits milliseconds.
    /// </summary>
    public static readonly IReadOnlyList<double> DurationBuckets =
        [0.005, 0.01, 0.025, 0.05, 0.1, 0.25, 0.5, 1, 2.5, 5, 10];

    public static string ErrorType(Result result) =>
        result.Errors.FirstOrDefault()?.Code ?? Error.Unknown.Code;
}
