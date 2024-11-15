using FluentValidation;
using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Domain.Widgets.Types;

public class BaseWidgetValidator<T> : AbstractValidator<T> where T : BaseWidget
{
    public BaseWidgetValidator(OperationType type)
    {
        RuleFor(x => x.IsOperationTypeSupported(type))
            .Equal(true)
            .WithMessage("Operation type is not supported");
    }
}
