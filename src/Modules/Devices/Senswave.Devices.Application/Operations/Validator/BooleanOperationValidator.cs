using FluentValidation;
using FluentValidation.Validators;
using Senswave.Devices.Application.Operations.Extensions;
using Senswave.Devices.Application.Operations.Features;
using Senswave.Devices.Domain.Operations.Models;
using System.Text.Json;

namespace Senswave.Devices.Application.Operations.Validator;

internal class BooleanOperationValidator<T> : PropertyValidator<T, string> where T : BaseOperationCommand
{
    public override string Name => nameof(BooleanOperationValidator<T>);

    public override bool IsValid(ValidationContext<T> context, string configuration)
    {
        if (string.IsNullOrWhiteSpace(configuration))
            return false;

        try
        {
            var operation = JsonSerializer.Deserialize<BooleanOperation>(configuration);

            if (operation == null)
                return false;

            if (!ValidatorExtensions.IsJsonNameValid(context.InstanceToValidate.IsJsonMatch, operation.JsonNames))
                return false;

            if (!operation.ShouldTreatAsString)
                return true;

            if (!ValidatorExtensions.IsValueValid(operation.OnValue))
                return false;

            if (!ValidatorExtensions.IsValueValid(operation.Offalue))
                return false;

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
