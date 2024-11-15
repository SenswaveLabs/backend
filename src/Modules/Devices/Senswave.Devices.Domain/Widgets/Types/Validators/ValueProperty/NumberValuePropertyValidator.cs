using FluentValidation;
using FluentValidation.Validators;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Types.Number;
using Senswave.Devices.Domain.Widgets.Types.Interfaces;
using System.Globalization;

namespace Senswave.Devices.Domain.Widgets.Types.Validators.ValueProperty;

public class NumberValuePropertyValidator<T>(OperationType type) : PropertyValidator<T, string> where T : IValueOption
{
    public override string Name => "NumberValuePayload";

    public override bool IsValid(ValidationContext<T> context, string value)
    {
        // Ignore Other Operation Type
        if (type != OperationType.NumberValue)
            return true;

        if (value is null)
            return false;

        var result = NumberOperation.ParseNumber(value, out var parsedValue);

        if (!result)
            return false;

        context.InstanceToValidate.Value = parsedValue.ToString(CultureInfo.InvariantCulture);

        return true;
    }
}
