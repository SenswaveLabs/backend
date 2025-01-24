using FluentValidation;

namespace Senswave.Devices.Domain.Operations.Types.Integer;

public class IntegerOperationValidator : AbstractValidator<IntegerOperation>
{
    public IntegerOperationValidator()
    {
        RuleFor(x => x.Configuration)
            .SetValidator(new BaseOperationConfigurationValidator());

        RuleFor(x => x.Configuration)
            .NotNull();

        RuleFor(x => x.Configuration.Min)
            .LessThanOrEqualTo(x => x.Configuration.Max)
            .When(x => x.Configuration.Ranged);
    }
}
