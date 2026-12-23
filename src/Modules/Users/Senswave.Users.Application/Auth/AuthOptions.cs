using Senswave.Users.Application.Auth.Google;
using Senswave.Users.Domain;

namespace Senswave.Users.Application.Auth;

public class AuthOptions
{
    public const string SectionName = $"{UsersOptions.SectionName}:Auth";

    public int AccessTokenExpirationMinutes { get; set; } = 5;

    public int RefreshTokenExpirationDays { get; set; } = 14;

    public GoogleAuthOptions Google { get; set; } = new();
}
