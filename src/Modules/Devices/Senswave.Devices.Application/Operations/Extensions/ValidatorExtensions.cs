namespace Senswave.Devices.Application.Operations.Extensions;

public static class ValidatorExtensions
{
    public static bool IsJsonNameValid(bool isJsonMatch, string[] names)
    {
        if (isJsonMatch)
            return true;

        if (names == null || names.Length == 0)
            return false;

        return true;
    }

    public static bool IsValueValid(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        if (value.Length < 1 || value.Length > 255)
            return false;

        return true;
    }
}
