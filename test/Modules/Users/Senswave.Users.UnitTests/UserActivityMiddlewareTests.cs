using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Senswave.Abstractions.Contexts;
using Senswave.Users.Domain.Repositories;
using Senswave.Users.Infrastructure.Middlewares;

namespace Senswave.Users.UnitTests;

[Trait("Collection", "UnitTests")]
public sealed class UserActivityMiddlewareTests : IDisposable
{
    private readonly MemoryCache _cache = new(new MemoryCacheOptions());
    private readonly Mock<ICommandUserRepository> _repositoryMock = new();
    private int _nextCalls;

    [Fact]
    public async Task SavesActivityOfEachUserOncePerInterval()
    {
        // Arrange
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();

        // Act
        await SendRequest(first);
        await SendRequest(first);
        await SendRequest(second);

        // Assert
        VerifySaves(first, Times.Once());
        VerifySaves(second, Times.Once());
        Assert.Equal(3, _nextCalls);
    }

    [Fact]
    public async Task SkipsAnonymousRequest()
    {
        // Act
        await SendRequest(Guid.Empty);

        // Assert
        _repositoryMock.VerifyNoOtherCalls();
        Assert.Equal(1, _nextCalls);
    }

    [Fact]
    public async Task FailedSaveDoesNotFailTheRequestAndIsRetried()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _repositoryMock
            .SetupSequence(x => x.MarkActive(userId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("database is down"))
            .Returns(Task.CompletedTask);

        // Act
        await SendRequest(userId);
        await SendRequest(userId);

        // Assert
        VerifySaves(userId, Times.Exactly(2));
        Assert.Equal(2, _nextCalls);
    }

    public void Dispose() => _cache.Dispose();

    private Task SendRequest(Guid userId)
    {
        var requestContext = Mock.Of<IRequestContext>(x => x.UserId == userId);
        var middleware = new UserActivityMiddleware(
            requestContext,
            _cache,
            _repositoryMock.Object,
            TimeProvider.System,
            NullLogger<UserActivityMiddleware>.Instance);

        return middleware.InvokeAsync(new DefaultHttpContext(), _ =>
        {
            _nextCalls++;
            return Task.CompletedTask;
        });
    }

    private void VerifySaves(Guid userId, Times times) =>
        _repositoryMock.Verify(x => x.MarkActive(userId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), times);
}
