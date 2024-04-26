using FluentValidation;
using Senswave.Devices.Application.Operations.Validator;
using Senswave.Devices.Domain.Enums;

namespace Senswave.Devices.Application.Operations.Featires.PostOperation;

internal class PostOperationValidator : AbstractValidator<PostOperationCommand>
{
    public PostOperationValidator()
    {
        RuleFor(x => x.OperationConfiguration)
            .NotEmpty()
            .When(x => x.IsJsonMatch || x.Type != OperationType.TextValue);

        RuleFor(x => x.OperationConfiguration)
            .SetValidator(new BooleanOperationValidator<PostOperationCommand>())
            .When(x => x.Type == OperationType.TextValue);
    }
}
