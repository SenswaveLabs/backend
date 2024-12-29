using Refit;
using Senswave.Homes.Api.Homes.Features.PostHome;
using Senswave.Homes.Api.Homes.Features.PutHomeBroker;

namespace Senswave.Presentation.Seed.Homes.Clients;

public interface IHomeClient
{
    [Post("/homes/homes")]
    Task<HomeCreatedResponse> CreateHome([Authorize(scheme: "Bearer")] string token, CreateHomeRequest home);

    [Put("/homes/homes/{homeId}/broker")]
    Task AssignBrokerToHome([Authorize(scheme: "Bearer")] string token, Guid homeId, [Body] PutHomeBrokerRequest request);
}
