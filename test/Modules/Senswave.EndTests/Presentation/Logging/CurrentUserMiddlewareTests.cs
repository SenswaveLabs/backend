using Microsoft.AspNetCore.Http;
using Senswave.Abstractions.Contexts;
using Senswave.Infrastructure.Diagnostics.Logging;
using Senswave.Infrastructure.Web.Diagnostics;
using System.Diagnostics;

namespace Senswave.EndTests.Presentation.Logging;

[Trait("Collection", "UnitTests")]
public sealed class CurrentUserMiddlewareTests
{
    [Fact]
    public async Task SignedInUser_IsKnownInChildActivitiesButNotInBaggage()
    {
        // Arrange
        var userId = Guid.NewGuid();
        using var request = new Activity("request").Start();

        // Act
        await new CurrentUserMiddleware(new RequestContext(userId)).InvokeAsync(new DefaultHttpContext(), _ => Task.CompletedTask);
        using var child = new Activity("child").Start();

        // Assert
        Assert.Equal(userId.ToString(), child.GetCurrentUser());
        Assert.Empty(child.Baggage);
    }

    [Fact]
    public async Task AnonymousRequest_HasNoUser()
    {
        // Arrange
        using var request = new Activity("request").Start();

        // Act
        await new CurrentUserMiddleware(new RequestContext(Guid.Empty)).InvokeAsync(new DefaultHttpContext(), _ => Task.CompletedTask);

        // Assert
        Assert.Null(request.GetCurrentUser());
    }

    private sealed record RequestContext(Guid UserId) : IRequestContext;
}
