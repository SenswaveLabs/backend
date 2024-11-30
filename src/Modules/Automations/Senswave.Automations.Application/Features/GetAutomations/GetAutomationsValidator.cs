using FluentValidation;

namespace Senswave.Automations.Application.Features.GetAutomations;

public class GetAutomationsValidator: AbstractValidator<GetAutomationsQuery>
{
    public GetAutomationsValidator()
    {
        RuleFor(x => x.HomeId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}