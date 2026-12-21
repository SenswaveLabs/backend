using Senswave.Users.Application.Auth.Google;
using Senswave.Users.Domain;

namespace Senswave.Users.Application.Auth;

public class AuthOptions
{
    public const string SectionName = $"{UsersOptions.SectionName}:Auth";

    /// <summary>
    /// Lifetime of an access token. Clients get a new one from the refresh token after it expires.
    /// </summary>
    public int AccessTokenExpirationMinutes { get; set; } = 5;

    public int RefreshTokenExpirationDays { get; set; } = 14;

    public GoogleAuthOptions Google { get; set; } = new();
}
