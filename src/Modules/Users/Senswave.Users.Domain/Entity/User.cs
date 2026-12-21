using Microsoft.AspNetCore.Identity;
using Senswave.Users.Domain.Enums;

namespace Senswave.Users.Domain.Entity;

public class User : IdentityUser<Guid>
{
    public List<UserConsents> UserConsents { get; set; } = [];

    public Language Language { get; set; } = Language.English;

    public Theme Theme { get; set; } = Theme.Default;

    /// <summary>
    /// Last time the user made an authenticated request, saved at most once per
    /// <see cref="Options.UserActivityOptions.TrackingIntervalMinutes"/>. Empty until the first
    /// request after the column was added.
    /// </summary>
    public DateTime? LastActiveAtUtc { get; set; }
}
