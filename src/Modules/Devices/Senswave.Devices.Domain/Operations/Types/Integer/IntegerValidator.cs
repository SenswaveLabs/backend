using FluentValidation;

namespace Senswave.Devices.Domain.Operations.Types.Integer;

public class IntegerValidator : AbstractValidator<IntegerOperation>
{
    public IntegerValidator()
    {
        RuleFor(x => new IntegerOperation()
        {
            IsJson = x.IsJson,
            JsonNames = x.JsonNames
        }).SetValidator(new BaseValidator());

        RuleFor(x => x.Minimal)
            .NotNull()
            .When(x => x.IsRanged)
            .NotEmpty()
            .When(x => x.IsRanged);

        RuleFor(x => x.Maximal)
            .NotNull()
            .When(x => x.IsRanged)
            .NotEmpty()
            .When(x => x.IsRanged);

        RuleFor(x => x.Maximal)
            .GreaterThan(x => x.Minimal)
            .When(x => x.IsRanged);
    }
}
