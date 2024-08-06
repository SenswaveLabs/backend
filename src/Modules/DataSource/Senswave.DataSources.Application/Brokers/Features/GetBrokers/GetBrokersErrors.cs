using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Application.Brokers.Features.GetBrokers;

public static class GetBrokersErrors
{
    public static Error BrokersNotFound => Error.NotFound("BrokersNotFound", "No brokers found.");
}
