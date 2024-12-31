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
            .NotEmpty()
            .NotEqual(Language.Invalid);

        RuleFor(x => x.Theme)
            .NotEmpty()
            .NotEqual(Theme.Invalid);
    }
}
