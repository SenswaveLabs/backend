namespace Senswave.Users.Domain.Options;

public class UserActivityOptions
{
    public const string SectionName = $"{UsersOptions.SectionName}:Activity";

    public int TrackingIntervalMinutes { get; set; } = 10;
}
