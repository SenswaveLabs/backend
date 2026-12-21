namespace Senswave.Infrastructure.Diagnostics.OpenTelemetry;

/// <summary>
/// Names of the meters of Senswave modules. The programs export every meter that matches
/// <see cref="All"/>, so a new module meter needs no change in the programs.
/// </summary>
public static class SenswaveMeters
{
    public const string All = "Senswave.*";

    public const string Users = "Senswave.Users";

    public const string Devices = "Senswave.Devices";

    public const string Homes = "Senswave.Homes";

    public const string Automations = "Senswave.Automations";

    public const string DataSources = "Senswave.DataSources";

    public const string BrokerConnection = "Senswave.DataSources.BrokerConnection";

    /// <summary>
    /// Bucket bounds in seconds for durations of our own work. The SDK default suits milliseconds.
    /// </summary>
    public static readonly IReadOnlyList<double> DurationBuckets =
        [0.005, 0.01, 0.025, 0.05, 0.1, 0.25, 0.5, 1, 2.5, 5, 10];

    /// <summary>
    /// The value of the <c>error.type</c> attribute: the code of the first error of a failure.
    /// Codes are constants, so the attribute has a small, fixed set of values.
    /// </summary>
    public static string ErrorType(Result result) =>
        result.Errors.FirstOrDefault()?.Code ?? Error.Unknown.Code;
}
