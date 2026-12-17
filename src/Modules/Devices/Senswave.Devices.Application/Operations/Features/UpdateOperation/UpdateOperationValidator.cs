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

        // Verified in datasource module
        RuleFor(x => x.Topic)
            .NotEmpty()
            .When(x => x.Topic is not null);

        RuleFor(x => x.DataSourceReferenceId)
            .NotEqual(Guid.Empty)
            .When(x => x.DataSourceReferenceId is not null);

        RuleFor(x => x)
            .Must(x => x.DataSourceReferenceId is null || x.Topic is null)
            .WithErrorCode(UpdateOperationErrors.OneDataSourceAllowed.Code)
            .WithMessage(UpdateOperationErrors.OneDataSourceAllowed.Description);
    }
}
