using Microsoft.AspNetCore.Http;
using Moq;
using Senswave.Abstractions.Contexts;
using Senswave.Users.Domain.Interfaces;
using Senswave.Users.Infrastructure.Middlewares;

namespace Senswave.Users.UnitTests;

[Trait("Collection", "UnitTests")]
public class UserActivityMiddlewareTests
{
    private readonly Mock<IRequestContext> _requestContextMock = new();
    private readonly Mock<IUserActivityService> _activityServiceMock = new();
    private readonly DefaultHttpContext _httpContext = new();

    [Fact]
    public async Task TracksSignedInUserAndCallsNext()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var nextCalled = false;
        _requestContextMock.Setup(x => x.UserId).Returns(userId);
        var middleware = new UserActivityMiddleware(_requestContextMock.Object, _activityServiceMock.Object);

        // Act
        await middleware.InvokeAsync(_httpContext, _ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        // Assert
        _activityServiceMock.Verify(x => x.Track(userId, It.IsAny<CancellationToken>()), Times.Once);
        Assert.True(nextCalled);
    }

    [Fact]
    public async Task SkipsAnonymousRequest()
    {
        // Arrange
        _requestContextMock.Setup(x => x.UserId).Returns(Guid.Empty);
        var middleware = new UserActivityMiddleware(_requestContextMock.Object, _activityServiceMock.Object);

        // Act
        await middleware.InvokeAsync(_httpContext, _ => Task.CompletedTask);

        // Assert
        _activityServiceMock.Verify(x => x.Track(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
