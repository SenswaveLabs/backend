using Microsoft.OpenApi.Models;
using Senswave.Api.DocumentFilters;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Senswave.Api.WellKnown;

public class WellKnownFilesDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        if (swaggerDoc.Info.Version != FilterNames.Diagnostics)
            return;

        // /.well-known/assetlinks.json
        swaggerDoc.Paths.Add("/.well-known/assetlinks.json", new OpenApiPathItem
        {
            Operations =
            {
                [OperationType.Get] = new OpenApiOperation
                {
                    Summary = "Android Asset Links",
                    Description = "Returns the Android assetlinks.json file for Digital Asset Links verification.",
                    Tags =
                    [
                        new OpenApiTag { Name = "Public" }
                    ],
                    Responses = new OpenApiResponses
                    {
                        ["200"] = new OpenApiResponse { Description = "assetlinks.json returned successfully" },
                        ["404"] = new OpenApiResponse { Description = "File not found" }
                    }
                }
            }
        });

        // /.well-known/apple-app-site-association
        swaggerDoc.Paths.Add("/.well-known/apple-app-site-association", new OpenApiPathItem
        {
            Operations =
            {
                [OperationType.Get] = new OpenApiOperation
                {
                    Summary = "Apple App Site Association",
                    Description = "Returns the apple-app-site-association file for iOS Universal Links and App Clips.",
                    Tags =
                    [
                        new OpenApiTag() { Name = "Public" }
                    ],
                    Responses = new OpenApiResponses
                    {
                        ["200"] = new OpenApiResponse { Description = "apple-app-site-association returned successfully" },
                        ["404"] = new OpenApiResponse { Description = "File not found" }
                    }
                }
            }
        });
    }
}