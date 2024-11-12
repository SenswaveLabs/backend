using FluentValidation;
using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Application.Operations.Features.PostOperation;

public class PostOperationValidator : AbstractValidator<PostOperationCommand>
{
    public PostOperationValidator()
    {
        RuleFor(x => x.OwnerId)
            .NotEmpty();

        RuleFor(x => x.DeviceId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .Length(3, 64);

        RuleFor(x => x.Topic)
            .Length(1, 1024);

        RuleFor(x => x.Type)
            .NotEqual(OperationType.Invalid)
            .NotEqual(OperationType.Empty);

        RuleFor(x => x.IsJsonMatch)
            .NotEmpty();

        RuleFor(x => x.OperationConfiguration)
            .NotEmpty()
            .MaximumLength(4096);
    }
}
