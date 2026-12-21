using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Senswave.Users.Domain;
using Senswave.Users.Domain.Repositories;
using Senswave.Users.Infrastructure.Services;

namespace Senswave.Users.UnitTests;

[Trait("Collection", "UnitTests")]
public sealed class UserActivityServiceTests : IDisposable
{
    private readonly MemoryCache _cache = new(new MemoryCacheOptions());
    private readonly Mock<ICommandUserRepository> _repositoryMock = new();
    private readonly UserActivityService _service;

    public UserActivityServiceTests()
    {
        _service = new UserActivityService(
            _cache,
            _repositoryMock.Object,
            Options.Create(new UsersOptions()),
            TimeProvider.System,
            NullLogger<UserActivityService>.Instance);
    }

    [Fact]
    public async Task SavesActivityOncePerInterval()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        await _service.Track(userId, CancellationToken.None);
        await _service.Track(userId, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(x => x.MarkActive(userId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SavesActivityOfEachUser()
    {
        // Act
        await _service.Track(Guid.NewGuid(), CancellationToken.None);
        await _service.Track(Guid.NewGuid(), CancellationToken.None);

        // Assert
        _repositoryMock.Verify(x => x.MarkActive(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task FailedSaveDoesNotThrowAndIsRetried()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _repositoryMock
            .SetupSequence(x => x.MarkActive(userId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("database is down"))
            .Returns(Task.CompletedTask);

        // Act
        await _service.Track(userId, CancellationToken.None);
        await _service.Track(userId, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(x => x.MarkActive(userId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    public void Dispose() => _cache.Dispose();
}
