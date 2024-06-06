using FluentValidation;
using Senswave.Devices.Application.Operations.Validator;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Models;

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
            .Length(1, 50);

        RuleFor(x => x.Topic)
            .Length(1, 50);

        RuleFor(x => x.Type)
            .NotEqual(OperationType.Invalid)
            .NotEqual(OperationType.Empty);

        RuleFor(x => x.IsJsonMatch)
            .NotEmpty();
        
        // TODO: How to validate when x.IsJsonMatch == false
        
        RuleFor(x => x.OperationConfiguration)
            .NotEmpty()
            .When(x => x.IsJsonMatch || x.Type != OperationType.TextValue)
            
            .SetValidator(new TextOperationValidator<PostOperationCommand>())
            .When(x => x.Type == OperationType.TextValue, ApplyConditionTo.CurrentValidator)

            .SetValidator(new BooleanOperationValidator<PostOperationCommand>())
            .When(x => x.Type == OperationType.BooleanValue, ApplyConditionTo.CurrentValidator)

            .SetValidator(new NumericOperationValidator<PostOperationCommand>())
            .When(x => x.Type == OperationType.NumberValue, ApplyConditionTo.CurrentValidator);
        
    }
}
