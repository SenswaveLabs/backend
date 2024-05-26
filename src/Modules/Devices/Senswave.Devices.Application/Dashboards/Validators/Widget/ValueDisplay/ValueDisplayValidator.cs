using FluentValidation;
using FluentValidation.Validators;
using Newtonsoft.Json;
using Senswave.Devices.Application.Dashboards.Extensions;
using Senswave.Devices.Domain.Dashboards.Models.ValueDisplay;

namespace Senswave.Devices.Application.Dashboards.Validators.Widget.ValueDisplay;

public class ValueDisplayValidator<T>: PropertyValidator<T, string>
{
    public override bool IsValid(ValidationContext<T> context, string value)
    {
        try
        {
            ValueDisplayWidget valueDisplayWidget = JsonConvert.DeserializeObject<ValueDisplayWidget>(value)!;

            if (valueDisplayWidget == null)
            {
                return false;
            }

            if (ValueDisplayValidator<T>.IsDisplayWrong(valueDisplayWidget.DefaultDisplay))
                return false;

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static bool IsDisplayWrong(string display) => !ValidatorExtension.IsStringValueValid(display);
    public override string Name => "ValueDisplayValidator";
}