namespace Senswave.DataSources.Application.Brokers.Features.GetClient;

internal sealed class GetClientStateErrors
{
    public static Error ConnectionNotFound => Error.NotFound("ConnectionNotFound", "Broker not found.");
    public static Error FailedToGetStatus => Error.NotFound("FailedToGetStatus");
}
