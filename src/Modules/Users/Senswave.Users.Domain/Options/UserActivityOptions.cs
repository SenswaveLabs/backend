namespace Senswave.Users.Domain.Options;

public class UserActivityOptions
{
    public const string SectionName = $"{UsersOptions.SectionName}:Activity";

    /// <summary>
    /// The last activity of a user is saved at most once in this time. Active user counts are
    /// exact to this interval.
    /// </summary>
    public int TrackingIntervalMinutes { get; set; } = 10;
}
