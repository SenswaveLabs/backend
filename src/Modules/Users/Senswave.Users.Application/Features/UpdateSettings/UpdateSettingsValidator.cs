using FluentValidation;
using Senswave.Users.Domain.Enums;

namespace Senswave.Users.Application.Features.UpdateSettings;

public class UpdateSettingsValidator : AbstractValidator<UpdateSettingsCommand>
{
    public UpdateSettingsValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Language)
            .NotEqual(Language.Invalid)
            .NotEqual(Language.Empty);

        RuleFor(x => x.Theme)
            .NotEqual(Theme.Invalid)
            .NotEqual(Theme.Empty);
    }
}
