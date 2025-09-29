using Microsoft.AspNetCore.Authorization;

namespace Senswave.Api.Public;

public static class PublicModuleExtensions
{
    public static IEndpointRouteBuilder UsePublicEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/.well-known/assetlinks.json", () =>
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", ".well-known", "assetlinks.json");
            return Results.File(path, "application/json", "assetlinks.json");

        }).WithTags(PublicModule.ModuleName)
           .WithName("Get Android Asset link")
           .WithMetadata(new AllowAnonymousAttribute());

        endpoints.MapGet("/.well-known/apple-app-site-association.json", () =>
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", ".well-known", "apple-app-site-association.json");
            return Results.File(path, "application/json", "apple-app-site-association.json");

        }).WithTags(PublicModule.ModuleName)
          .WithName("Get Android Association")
          .WithMetadata(new AllowAnonymousAttribute());

        return endpoints;
    }

}
