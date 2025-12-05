using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Senswave.Infrastructure.Web.Diagnostics.Health;

public class HealthEndpointDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        if (swaggerDoc.Info.Version != DiagnosticModule.GroupName)
            return;

        swaggerDoc.Paths.Add("/api/health", new OpenApiPathItem
        {
            Operations = {
                [OperationType.Get] = new OpenApiOperation
                {
                    Summary = "Health Check",
                    Description = "Returns application health status in HealthChecks.UI format. Be aware that endpoint works on Helath port not default http port",
                    Tags =
                    [
                        new() { Name = "System" }
                    ],
                    Parameters = [
                        new() { Name = "token", AllowEmptyValue = true, In = ParameterLocation.Query }
                    ],
                    Responses = {
                        ["200"] = new OpenApiResponse { Description = "Healthy" },
                        ["503"] = new OpenApiResponse { Description = "Unhealthy" }
                    }
                }
            }
        });
    }
}
