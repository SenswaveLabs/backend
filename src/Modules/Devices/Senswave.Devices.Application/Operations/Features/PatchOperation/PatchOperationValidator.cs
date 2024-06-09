using FluentValidation;
using Senswave.Devices.Application.Operations.Features.PostOperation;
using Senswave.Devices.Application.Operations.Validator;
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
        
        // For PATCH operation configuration can be empty
        
        RuleFor(x => x.OperationConfiguration)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.OperationConfiguration) || x.Type == null, 
                ApplyConditionTo.CurrentValidator)
            
            .SetValidator(new TextOperationValidator<PatchOperationCommand>())
            .When(x => x.Type == OperationType.TextValue, ApplyConditionTo.CurrentValidator)

            .SetValidator(new BooleanOperationValidator<PatchOperationCommand>())
            .When(x => x.Type == OperationType.BooleanValue, ApplyConditionTo.CurrentValidator)

            .SetValidator(new NumericOperationValidator<PatchOperationCommand>())
            .When(x => x.Type == OperationType.NumberValue, ApplyConditionTo.CurrentValidator);
            
    }
}