using FluentValidation;
using FluentValidation.Validators;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.Interfaces;
using System.Globalization;

namespace Senswave.Devices.Domain.Widgets.Types.Validators.ValueProperty;

public class IntegerValuePropertyValidator<T>(OperationType type) : PropertyValidator<T, string> where T : IValueOption
{
    public override string Name => "IntegerValuePayload";

    public override bool IsValid(ValidationContext<T> context, string value)
    {
        // Ignore Other Operation Type
        if (type != OperationType.IntegerValue)
            return true;

        if (value is null)
            return false;

        var result = int.TryParse(value, out _);

        if (!result)
            return false;

        context.InstanceToValidate.Value = value.ToString(CultureInfo.InvariantCulture);

        return true;
    }
}
