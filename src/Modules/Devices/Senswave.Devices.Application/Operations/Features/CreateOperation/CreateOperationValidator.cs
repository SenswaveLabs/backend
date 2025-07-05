using FluentValidation;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Shared.Entities;

namespace Senswave.Devices.Application.Operations.Features.CreateOperation;

public class CreateOperationValidator : AbstractValidator<CreateOperationCommand>
{
    public CreateOperationValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .Length(AllowedLengths.Names.MinLength, AllowedLengths.Names.MaxLength);

        RuleFor(x => x.Topic)
            .Matches(@"^(?!\/)(?!.*\/\/)[\x20-\x7E]+$")
            .Length(1, 1024);

        RuleFor(x => x.Type)
            .NotEqual(OperationType.Invalid)
            .NotEqual(OperationType.Empty);
    }
}
