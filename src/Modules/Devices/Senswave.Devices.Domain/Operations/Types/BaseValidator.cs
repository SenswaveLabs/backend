using FluentValidation;

namespace Senswave.Devices.Domain.Operations.Types;

public class BaseValidator : AbstractValidator<BaseOperation>
{
    public BaseValidator()
    {
        RuleFor(x => x.JsonNames)
            .Must(x => x.Length > 0 && x.Length < 10)
            .When(x => x.IsJson);

        RuleForEach(x => x.JsonNames)
            .Must(x => x.Length > 0)
            .ChildRules(names =>
            {
                names.RuleFor(name => name)
                     .NotEmpty()
                     .Length(1, 32);
            })
            .When(x => x.IsJson);
    }
}
