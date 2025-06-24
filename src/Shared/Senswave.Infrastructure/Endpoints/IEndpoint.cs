using Microsoft.AspNetCore.Routing;

namespace Senswave.Infrastructure.Endpoints;

public interface IEndpoint
{
    void Map(IEndpointRouteBuilder app);
}
