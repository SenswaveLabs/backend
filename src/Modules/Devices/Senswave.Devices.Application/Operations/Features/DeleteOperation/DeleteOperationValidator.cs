using FluentValidation;

namespace Senswave.Devices.Application.Operations.Features.DeleteOperation;

public class DeleteOperationValidator : AbstractValidator<DeleteOperationCommand>
{
    public DeleteOperationValidator()
    {
        RuleFor(x => x.OwnerId)
            .NotEmpty();
        RuleFor(x => x.OperationId)
            .NotEmpty();
    }
}