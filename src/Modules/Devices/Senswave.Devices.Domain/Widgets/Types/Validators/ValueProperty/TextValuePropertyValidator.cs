using FluentValidation;
using FluentValidation.Validators;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.Interfaces;

namespace Senswave.Devices.Domain.Widgets.Types.Validators.ValueProperty;

public class TextValuePropertyValidator<T>(OperationType type) : PropertyValidator<T, string> where T : IValueOption
{
    public override string Name => "TextValuePayload";

    public override bool IsValid(ValidationContext<T> context, string value)
    {
        // Ignore Other Operation Type
        if (type != OperationType.TextValue)
            return true;

        if (value is null)
            return false;

        if (value.Length > 255)
            return false;

        return true;
    }
}
