using FluentValidation;
using FluentValidation.Validators;
using Newtonsoft.Json;
using Senswave.Devices.Application.Dashboards.Extensions;
using Senswave.Devices.Domain.Dashboards.Models.Switch;

namespace Senswave.Devices.Application.Dashboards.Validators.Widget.Switch;

public class SwitchValidator<T>: PropertyValidator<T, string>
{
    public override bool IsValid(ValidationContext<T> context, string value)
    {
        try
        {
            SwitchWidget switchWidget = JsonConvert.DeserializeObject<SwitchWidget>(value);

            if (switchWidget == null)
            {
                return false;
            }

            if (IsValuesWrong(switchWidget.OffValue, switchWidget.OnValue))
                return false;

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private bool IsValuesWrong(string offValue, string onValue)
    {
        return !ValidatorExtension.IsStringValueValid(offValue) || !ValidatorExtension.IsStringValueValid(onValue);
    }
    
    public override string Name => "SwitchButtonValidator";
}