using Microsoft.AspNetCore.Identity;

namespace Senswave.Users.Infrastructure.Options;

public class PasswordResetTokenOptions : DataProtectionTokenProviderOptions
{
    public const string ProviderName = "PasswordReset";

    public PasswordResetTokenOptions()
    {
        Name = ProviderName;
        TokenLifespan = TimeSpan.FromMinutes(5);
    }
}
