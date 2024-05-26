using FluentValidation;
using FluentValidation.Validators;
using Newtonsoft.Json;
using Senswave.Devices.Application.Dashboards.Extensions;
using Senswave.Devices.Domain.Dashboards.Models.TextSender;

namespace Senswave.Devices.Application.Dashboards.Validators.Widget.Text;

public class TextSenderValidator<T>: PropertyValidator<T, string>
{
    public override bool IsValid(ValidationContext<T> context, string value)
    {
        try
        {
            TextSenderWidget textSenderWidget = JsonConvert.DeserializeObject<TextSenderWidget>(value)!;

            if (textSenderWidget == null)
            {
                return false;
            }

            if (TextSenderValidator<T>.IsPayloadWrong(textSenderWidget.DefaultPayload))
                return false;

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static bool IsPayloadWrong(string defaultPayload) 
        => !ValidatorExtension.IsStringValueValid(defaultPayload);

    public override string Name => "TextSenderValidator";
}