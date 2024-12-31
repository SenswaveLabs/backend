using Refit;
using Senswave.Homes.Api.Homes.Features.CreateHome;
using Senswave.Homes.Api.Homes.Features.SetHomeDataSource;

namespace Senswave.Presentation.Seed.Homes.Clients;

public interface IHomeClient
{
    [Post("/homes/homes")]
    Task<HomeCreatedResponse> CreateHome([Authorize(scheme: "Bearer")] string token, CreateHomeRequest home);

    [Put("/homes/homes/{homeId}/broker")]
    Task AssignBrokerToHome([Authorize(scheme: "Bearer")] string token, Guid homeId, [Body] AssignHomeDataSourceRequest request);
}
