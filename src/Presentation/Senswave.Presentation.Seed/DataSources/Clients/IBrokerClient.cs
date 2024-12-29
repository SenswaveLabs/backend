using Refit;
using Senswave.DataSources.Api.Brokers.Brokers.Features.GetBrokers;
using Senswave.DataSources.Api.Brokers.Brokers.Features.PostBroker;

namespace Senswave.Presentation.Seed.DataSources.Clients;

public interface IBrokerClient
{
    [Post("/datasources/brokers")]
    Task<BrokerCreatedResponse> CreateBroker([Authorize(scheme: "Bearer")] string token, CreateBrokerRequest dto);

    [Get("/datasources/brokers")]
    Task<BrokerListDto> GetBrokers([Authorize(scheme: "Bearer")] string token);
}
