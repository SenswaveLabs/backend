using Senswave.Users.Api.Features.PatchSettings;
using Senswave.Users.Application.Features.PatchSettings;
using Senswave.Users.Domain.Extensions;

namespace Senswave.Users.Api.Extensions;

internal static class SettingsMappers
{
    public static PatchSettingsCommand ToCommand(this PatchSettingsDto dto, Guid user)
        => new()
        {
            UserId = user,
            Language = dto.Language.ToLanguageEnum(),
            Theme = dto.Theme.ToThemeEnum(),
        };
}
