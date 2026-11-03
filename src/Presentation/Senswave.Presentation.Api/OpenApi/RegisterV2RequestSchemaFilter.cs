using Microsoft.OpenApi;
using Senswave.Users.Api.Auth.RegisterV2;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text.Json.Nodes;

namespace Senswave.Api.OpenApi;

internal sealed class RegisterV2RequestSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type != typeof(RegisterV2Request) ||
            schema is not OpenApiSchema registerSchema ||
            registerSchema.Properties is null ||
            !registerSchema.Properties.TryGetValue("source", out var sourceSchema) ||
            sourceSchema is not OpenApiSchema sourcePropertySchema)
        {
            return;
        }

        sourcePropertySchema.Enum =
        [
            JsonValue.Create("web"),
            JsonValue.Create("mobile")
        ];
        sourcePropertySchema.Description = "Registration client. Allowed values: `web`, `mobile`. Defaults to `mobile` when omitted.";
    }
}
