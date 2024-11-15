using FluentValidation;
using FluentValidation.Validators;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.Interfaces;

namespace Senswave.Devices.Domain.Widgets.Types.Validators.ValueProperty;

public class BooleanValuePropertyValidator<T>(OperationType type) : PropertyValidator<T, string> where T : IValueOption
{
    public override string Name => "BooleanValuePayload";

    public override bool IsValid(ValidationContext<T> context, string value)
    {
        // Ignore Other Operation Type
        if (type != OperationType.BooleanValue)
            return true;

        if (value is null)
            return false;

        if (value == "true" || value == "false")
            return true;

        return false;
    }
}
