using Moq;
using Senswave.Homes.Application.Homes.Features.PatchHome;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.ValueObjects;
using Senswave.Homes.Domain.ShareHomes.Enums;
using Senswave.Homes.Domain.ShareHomes.Repositories;
using Microsoft.Extensions.Logging;
using Senswave.Homes.Domain.ShareHomes.Entities;

public class PatchHomeCommandHandlerTests
{
    private readonly Mock<IHomeRepository> _homeRepositoryMock = new();
    private readonly Mock<IHomeSharingRepository> _homeSharingRepositoryMock = new();
    private readonly Mock<ILogger<PatchHomeCommandHandler>> _loggerMock = new();
    private readonly PatchHomeCommandHandler _handler;

    public PatchHomeCommandHandlerTests()
    {
        _handler = new PatchHomeCommandHandler(_homeRepositoryMock.Object, _homeSharingRepositoryMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task HomeNotFoundReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var command = new PatchHomeCommand { UserId = userId, HomeId = homeId };
        Home? home = null;
        HomeSharing? homeSharing = null;
        _homeRepositoryMock.Setup(r => r.GetHome(command.UserId, command.HomeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(home);
        _homeSharingRepositoryMock.Setup(r => r.GetHomeSharingByHomeAndUser(command.HomeId, command.UserId, HomeSharingType.Manage, It.IsAny<CancellationToken>()))
            .ReturnsAsync(homeSharing);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains(PatchHomeError.HomeNotFound, result.Errors);
    }

    [Fact]
    public async Task SharedHomeNameIsUpdated()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var command = new PatchHomeCommand { UserId = userId, HomeId = homeId, Name="Name123" };
        var sharedHome = new Home { Id = homeId };
        var homeSharing = new HomeSharing { Home = sharedHome };
        Home? home = null;

        _homeRepositoryMock.Setup(r => r.GetHome(command.UserId, command.HomeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(home);

        _homeSharingRepositoryMock.Setup(r => r.GetHomeSharingByHomeAndUser(command.HomeId, command.UserId, HomeSharingType.Manage, It.IsAny<CancellationToken>()))
            .ReturnsAsync(homeSharing);

        _homeRepositoryMock.Setup(r => r.HomeExists(command.UserId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(command.Name, result.Data.Name);
    }

    [Fact]
    public async Task SharedHomeNameIsUsed()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var command = new PatchHomeCommand { UserId = userId, HomeId = homeId, Name="Name123" };
        var sharedHome = new Home { Id = homeId };
        var homeSharing = new HomeSharing { Home = sharedHome };
        Home? home = null;

        _homeRepositoryMock.Setup(r => r.GetHome(command.UserId, command.HomeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(home);

        _homeSharingRepositoryMock.Setup(r => r.GetHomeSharingByHomeAndUser(command.HomeId, command.UserId, HomeSharingType.Manage, It.IsAny<CancellationToken>()))
            .ReturnsAsync(homeSharing);

        _homeRepositoryMock.Setup(r => r.HomeExists(command.UserId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task HomeNameIsUsed()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var command = new PatchHomeCommand { UserId = userId, HomeId = homeId, Name = "newName" };
        var home = new Home { Id = homeId, Name = "currentName" };
        _homeRepositoryMock.Setup(r => r.GetHome(command.UserId, command.HomeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(home);
        _homeRepositoryMock.Setup(r => r.HomeExists(command.UserId, command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task HomeNameIsUpdated()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var command = new PatchHomeCommand { UserId = userId, HomeId = homeId, Name = "newName" };
        var home = new Home { Id = homeId, Name = "currentName" };
        _homeRepositoryMock.Setup(r => r.GetHome(command.UserId, command.HomeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(home);
        _homeRepositoryMock.Setup(r => r.HomeExists(command.UserId, command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(command.Name, home.Name);
    }

    [Fact]
    public async Task UpdatesDescriptionAndIcon()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var command = new PatchHomeCommand { UserId = userId, HomeId = homeId, Description = "New description", Icon = "newIcon" };
        var home = new Home { Id = homeId };
        _homeRepositoryMock.Setup(r => r.GetHome(command.UserId, command.HomeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(home);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(command.Description, home.Description);
        Assert.Equal(command.Icon, home.Icon);
    }

    [Fact]
    public async Task RemoveLocationSetsLocationToNull()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var command = new PatchHomeCommand { UserId = userId, HomeId = homeId, RemoveLocalization = true };
        var home = new Home { Id = homeId, Location = new Location { Latitude = 10, Longitude = 20 } };
        _homeRepositoryMock.Setup(r => r.GetHome(command.UserId, command.HomeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(home);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(home.Location);
    }

    [Fact]
    public async Task UpdatesLocationIfChanged()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var command = new PatchHomeCommand { UserId = userId, HomeId = homeId, Latitude = 12.34, Longitude = 56.78 };
        var home = new Home { Id = homeId, Location = new Location { Latitude = 10, Longitude = 20 } };
        _homeRepositoryMock.Setup(r => r.GetHome(command.UserId, command.HomeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(home);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(command.Latitude, home.Location.Latitude);
        Assert.Equal(command.Longitude, home.Location.Longitude);
    }

    [Fact]
    public async Task UpdatesLocationIfOneChanged()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var command = new PatchHomeCommand { UserId = userId, HomeId = homeId, Longitude = 56.78 };
        var home = new Home { Id = homeId, Location = new Location { Latitude = 10, Longitude = 20 } };
        _homeRepositoryMock.Setup(r => r.GetHome(command.UserId, command.HomeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(home);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(command.Longitude, home.Location.Longitude);
    }
}
