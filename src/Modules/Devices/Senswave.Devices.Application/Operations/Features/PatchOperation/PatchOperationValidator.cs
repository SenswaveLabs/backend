using FluentValidation;
using Senswave.Devices.Domain.Enums;

namespace Senswave.Devices.Application.Operations.Features.PatchOperation;

public class PatchOperationValidator: AbstractValidator<PatchOperationCommand>
{
    public PatchOperationValidator()
    {
        RuleFor(x => x.OperationId)
            .NotEmpty();

        RuleFor(x => x.OwnerId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .Length(0, 50);

        RuleFor(x => x.Topic)
            .Length(0, 50);

        RuleFor(x => x.Type)
            .NotEqual(OperationType.Invalid);

        RuleFor(x => x.OperationConfiguration)
            .NotEmpty()
            .MaximumLength(1024);
    }
}