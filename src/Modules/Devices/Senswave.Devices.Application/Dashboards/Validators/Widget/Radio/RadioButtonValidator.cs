using FluentValidation;
using FluentValidation.Validators;
using Newtonsoft.Json;
using Senswave.Devices.Application.Dashboards.Extensions;
using Senswave.Devices.Domain.Dashboards.Models.RadioButton;

namespace Senswave.Devices.Application.Dashboards.Validators.Widget.Radio;

public class RadioButtonValidator<T>: PropertyValidator<T, string>
{
    public override bool IsValid(ValidationContext<T> context, string value)
    {
        try
        {
            RadioButtonWidget radioButtonWidget = JsonConvert.DeserializeObject<RadioButtonWidget>(value)!;

            if (radioButtonWidget == null)
            {
                return false;
            }

            foreach (var option in radioButtonWidget.Options)
            {
                if (RadioButtonValidator<T>.IsOptionFalse(option))
                    return false;
            }

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static bool IsOptionFalse(RadioButtonOption option) => string.IsNullOrEmpty(option.OptionName) || string.IsNullOrEmpty(option.Icon) ||
               !ValidatorExtension.IsStringValueValid(option.Value);
    public override string Name => "RadioButtonValidator";
}