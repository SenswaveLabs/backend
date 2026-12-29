using Microsoft.AspNetCore.Http;
using Senswave.Abstractions.Contexts;
using Senswave.Infrastructure.Diagnostics.Logging;
using System.Diagnostics;

namespace Senswave.Infrastructure.Web.Diagnostics;

public class CurrentUserMiddleware(IRequestContext requestContext) : IMiddleware
{
    public Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        if (requestContext.UserId != Guid.Empty)
            Activity.Current?.SetCurrentUser(requestContext.UserId.ToString());

        return next(context);
    }
}
