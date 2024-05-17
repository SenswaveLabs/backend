using FluentValidation;

namespace Senswave.Devices.Application.Operations.Features.PutOperationValue;

public class PutOperationValueValidator : AbstractValidator<PutOperationValueCommand>
{
    public PutOperationValueValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.OperationId)
            .NotEmpty();
    }
}
