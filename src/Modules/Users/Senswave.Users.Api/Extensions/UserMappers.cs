using Senswave.Users.Api.Features.GetSettings;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Extensions;

namespace Senswave.Users.Api.Extensions;

public static class UserMappers
{
    public static GetUserDto ToDto(this User user) => new()
        {
            Id = user.Id,
            Email = user.Email!,
            Language = user.Language.ToLanguageString(),
            Theme = user.Theme.ToThemeString(),
        };
}
