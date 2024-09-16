namespace Senswave.Homes.Application.Homes.Features.PutHomeLocation;

public static class PutHomeLocationErrors
{
    public static Error HomeNotFound =>
        Error.NotFound("HomeNotFound", "Can not put location. Home with provided id not found.");
}