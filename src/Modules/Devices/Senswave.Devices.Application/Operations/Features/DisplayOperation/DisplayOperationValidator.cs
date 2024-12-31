using FluentValidation;

namespace Senswave.Devices.Application.Operations.Features.DisplayOperation;

public class DisplayOperationValidator : AbstractValidator<DisplayOperationQuery>
{
    public DisplayOperationValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.OperationId)
            .NotEmpty();
    }
}