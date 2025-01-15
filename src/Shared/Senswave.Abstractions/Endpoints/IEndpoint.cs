using Microsoft.AspNetCore.Routing;

namespace Senswave.Abstractions.Endpoints;

public interface IEndpoint
{
    void Map(IEndpointRouteBuilder app);
}
