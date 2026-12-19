using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Application.Features.PutResultToAutomation;

public class PutResultValidator : AbstractValidator<PutResultCommand>
{
    public PutResultValidator()
    {
        RuleFor(x => x.AutomationId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Result)
            .NotNull();

        RuleFor(x => x.Result!)
            .ChildRules(result =>
            {
                result.RuleFor(x => x.Type).NotEqual(ResultType.Empty).NotEqual(ResultType.Invalid);
                result.RuleFor(x => x.Configuration).NotNull();
            })
            .When(x => x.Result is not null);
    }
}
