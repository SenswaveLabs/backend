using FluentValidation;
using FluentValidation.Validators;
using Senswave.Devices.Application.Operations.Extensions;
using Senswave.Devices.Application.Operations.Features;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Models.Numeric;
using System.Text.Json;

namespace Senswave.Devices.Application.Operations.Validator;

public class NumericOperationValidator<T> : PropertyValidator<T, string> where T : BaseOperationCommand
{
    public override string Name => nameof(NumericOperationValidator<T>);

    public override bool IsValid(ValidationContext<T> context, string configuration)
    {
        if (string.IsNullOrWhiteSpace(configuration))
            return false;

        try
        {
            var operation = JsonSerializer.Deserialize<NumericOperation>(configuration);

            if (operation == null)
                return false;

            if (ValidatorExtensions.IsJsonNameValid(context.InstanceToValidate.IsJsonMatch, operation.JsonNames))
                return false;

            if (!IsRangedValid(configuration, operation, context.InstanceToValidate.Type))
                return false;

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private bool IsRangedValid(string configuration, NumericOperation operation, OperationType type)
    {
        if (!operation.HasRangeCheck)
            return true;

        if (operation.IsIntegerType)
        {
            var intOperation = JsonSerializer.Deserialize<IntegerOperation>(configuration);

            if (intOperation == null)
                return false;

            if (intOperation.Minimal > intOperation.Maximal)
                return false;

            return true;
        }

        var doubleOperation = JsonSerializer.Deserialize<DoubleOperation>(configuration);

        if (doubleOperation == null)
            return false;

        if (doubleOperation.Minimal > doubleOperation.Maximal)
            return false;

        return true;
    }
}
