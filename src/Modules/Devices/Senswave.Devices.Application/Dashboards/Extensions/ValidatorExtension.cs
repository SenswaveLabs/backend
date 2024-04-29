namespace Senswave.Devices.Application.Dashboards.Extensions;

public class ValidatorExtension
{
    public static bool IsStringValueValid(string value)
    {
        return !string.IsNullOrEmpty(value) && value.Length < 100;
    }
}