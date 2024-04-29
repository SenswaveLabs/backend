using FluentValidation;
using FluentValidation.Validators;
using Newtonsoft.Json;
using Senswave.Devices.Application.Dashboards.Extensions;
using Senswave.Devices.Domain.Dashboards.Models.Button;

namespace Senswave.Devices.Application.Dashboards.Validators.Widget.Button;

public class ButtonValidator<T>: PropertyValidator<T, string>
{
    public override bool IsValid(ValidationContext<T> context, string value)
    {
        try
        {
            ButtonWidget buttonWidget = JsonConvert.DeserializeObject<ButtonWidget>(value);

            if (buttonWidget == null)
            {
                return false;
            }
            
            if (IsValueWrong(buttonWidget.Value))
                return false;

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private bool IsValueWrong(string value)
    {
        return !ValidatorExtension.IsStringValueValid(value);
    }

    public override string Name => "ButtonValidator";
}