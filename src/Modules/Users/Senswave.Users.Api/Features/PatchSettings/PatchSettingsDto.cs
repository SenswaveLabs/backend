namespace Senswave.Users.Api.Features.PatchSettings;

public record PatchSettingsDto
{
    public string Language { get; init; } = string.Empty;
    public string Theme { get; init; } = string.Empty;
}
