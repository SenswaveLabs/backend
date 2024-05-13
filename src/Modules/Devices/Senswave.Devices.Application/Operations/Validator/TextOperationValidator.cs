using FluentValidation.Validators;
using Senswave.Devices.Application.Operations.Extensions;
using Senswave.Devices.Application.Operations.Features;
using Senswave.Devices.Domain.Operations.Models;
using System.Text.Json;

namespace Senswave.Devices.Application.Operations.Validator;

internal class TextOperationValidator<T> : PropertyValidator<T, string> where T : BaseOperationCommand
{
    public override string Name => nameof(TextOperationValidator<T>);

    public override bool IsValid(FluentValidation.ValidationContext<T> context, string configuration)
    {
        if (string.IsNullOrWhiteSpace(configuration))
            return false;

        try
        {
            var operation = JsonSerializer.Deserialize<TextOperation>(configuration);

            if (operation == null)
                return false;

            if (!ValidatorExtensions.IsJsonNameValid(context.InstanceToValidate.IsJsonMatch, operation.JsonNames))
                return false;

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
