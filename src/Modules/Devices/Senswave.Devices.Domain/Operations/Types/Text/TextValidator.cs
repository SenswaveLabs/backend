using FluentValidation;

namespace Senswave.Devices.Domain.Operations.Types.Text;

public class TextValidator : AbstractValidator<TextOperation>
{
    public TextValidator()
    {
        RuleFor(x => new TextOperation()
        {
            IsJson = x.IsJson,
            JsonNames = x.JsonNames
        }).SetValidator(new BaseValidator());
    }
}
