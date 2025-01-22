using FluentValidation;

namespace Senswave.Devices.Domain.Operations.Types.Boolean;

public class BooleanOperationValidator : AbstractValidator<BooleanOperation>
{
    public BooleanOperationValidator()
    {
        RuleFor(x => x.Configuration)
            .SetValidator(new BaseOperationConfigurationValidator());
    }
}
