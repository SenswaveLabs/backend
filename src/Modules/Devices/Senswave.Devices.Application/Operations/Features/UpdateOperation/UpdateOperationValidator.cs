using Senswave.Abstractions.Entities;

namespace Senswave.Devices.Application.Operations.Features.UpdateOperation;

public class UpdateOperationValidator : AbstractValidator<UpdateOperationCommand>
{
    public UpdateOperationValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.OperationId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .Length(AllowedLengths.Names.MinLength, AllowedLengths.Names.MaxLength)
            .When(x => x.Name is not null);

        RuleFor(x => x.DataReferenceId)
            .NotEqual(Guid.Empty)
            .When(x => x.DataReferenceId is not null);
    }
}
