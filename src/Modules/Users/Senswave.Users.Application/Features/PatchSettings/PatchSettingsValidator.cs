using FluentValidation;
using Senswave.Users.Domain.Enums;

namespace Senswave.Users.Application.Features.PatchSettings;

public class PatchSettingsValidator : AbstractValidator<PatchSettingsCommand>
{
    public PatchSettingsValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Language)
            .NotEmpty()
            .NotEqual(Language.Invalid);

        RuleFor(x => x.Theme)
            .NotEmpty()
            .NotEqual(Theme.Invalid);
    }
}
