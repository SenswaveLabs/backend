using FluentValidation;
using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Application.Operations.Features.CreateOperation;

public class CreateOperationValidator : AbstractValidator<CreateOperationCommand>
{
    public CreateOperationValidator()
    {
        RuleFor(x => x.UserId)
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

        RuleFor(x => x.OperationConfiguration)
            .NotEmpty()
            .MaximumLength(4096);
    }
}
