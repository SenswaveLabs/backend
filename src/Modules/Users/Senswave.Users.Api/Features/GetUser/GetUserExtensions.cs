using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Extensions;

namespace Senswave.Users.Api.Features.GetUser;

internal static class GetSettingsExtensions
{
    public static GetUserResponse ToResponse(this User user) => new()
    {
        Id = user.Id,
        Email = user.Email!,
        Language = user.Language.ToLanguageString(),
        Theme = user.Theme.ToThemeString(),
    };
}
