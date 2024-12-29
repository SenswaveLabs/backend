namespace Senswave.Devices.Application.Devices.Features.PostDevice;

public class PostDeviceError
{
    public static Error DataSourceNotAssigned
        => Error.Failure("DataSourceNotAssigned", "Please assign data source to home before creating devices.");

    public static Error DeviceLimitReached 
        => Error.Conflict("DeviceLimitReached", "Limit of devices per home reached");

    public static Error FailedToCreate 
        => Error.Failure("FailedToCreate");

    public static Error AccessDeniedToHome 
        => Error.Failure("AccessDeniedToHome");

    public static Error NameAlreadyUsed 
        => Error.Conflict("NameAlreadyUsed", "Device with provided name has already exists in this home");
}