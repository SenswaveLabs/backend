using FluentValidation;

namespace Senswave.Devices.Domain.Operations.Types.Boolean;

public class BooleanValidator : AbstractValidator<BooleanOperation>
{
    public BooleanValidator()
    {
        RuleFor(x => new BooleanOperation()
        {
            IsJson = x.IsJson,
            JsonNames = x.JsonNames
        }).SetValidator(new BaseValidator());
    }
}
