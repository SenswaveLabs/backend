using FluentValidation;
using FluentValidation.Validators;
using Newtonsoft.Json;

namespace Senswave.Devices.Domain.Widgets.Types.ValueDisplay;

public class ValueDisplayValidator<T> : PropertyValidator<T, string>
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

    private static bool IsDisplayWrong(string display) => false;
    public override string Name => "ValueDisplayValidator";
}