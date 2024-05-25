using Senswave.Abstractions.Commands;
using Senswave.Users.Domain.Enums;

namespace Senswave.Users.Application.Features.PatchSettings;

public class PatchSettingsCommand : ICommand
{
    public Guid UserId { get; set; }
    public Language Language { get; set; } = Language.Invalid;
    public Theme Theme { get; set; } = Theme.Invalid;
}
