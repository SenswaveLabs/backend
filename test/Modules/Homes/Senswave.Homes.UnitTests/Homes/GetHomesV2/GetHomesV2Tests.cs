using MassTransit;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Senswave.Homes.Application.Homes.Features.GetHomesV2;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Sharings.Entities;
using Senswave.Homes.Domain.Sharings.Enums;
using Senswave.Homes.Domain.Sharings.Repositories;
using Senswave.Integration.DataSource.State;

namespace Senswave.Homes.UnitTests.Homes.GetHomesV2;

[Trait("Collection", "UnitTests")]
public class GetHomesV2Tests
{
    private readonly Mock<IHomeQueryRepository> _repositoryMock = new();
    private readonly Mock<IHomeSharingQueryRepository> _sharingRepositoryMock = new();
    private readonly Mock<IRequestClient<DataSourceStateRequest>> _dataSourceClientMock = new();

    [Fact]
    public async Task Handle_WhenNoHomesFound_ReturnsSuccessWithEmptyList()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetHomesV2Query
        {
            UserId = userId,
            Page = 1,
            Size = 10
        };

        _repositoryMock.Setup(x => x.GetHomes(userId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Home>());

        _sharingRepositoryMock.Setup(x => x.GetAllHomeSharingToUser(userId, HomeSharingType.Display, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<HomeSharing>());

        var handler = new GetHomesV2Handler(
            _repositoryMock.Object,
            _sharingRepositoryMock.Object,
            _dataSourceClientMock.Object,
            NullLogger<GetHomesV2Handler>.Instance);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task Handle_WhenHomesFoundWithoutDataSource_ReturnsSuccessWithHomes()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetHomesV2Query
        {
            UserId = userId,
            Page = 1,
            Size = 10
        };

        var home = new Home
        {
            Id = Guid.NewGuid(),
            OwnerId = userId,
            Name = "My Home"
        };

        _repositoryMock.Setup(x => x.GetHomes(userId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Home> { home });

        _sharingRepositoryMock.Setup(x => x.GetAllHomeSharingToUser(userId, HomeSharingType.Display, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<HomeSharing>());

        var handler = new GetHomesV2Handler(
            _repositoryMock.Object,
            _sharingRepositoryMock.Object,
            _dataSourceClientMock.Object,
            NullLogger<GetHomesV2Handler>.Instance);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Single(result.Data);
        var homeModel = result.Data.First();
        Assert.Equal(home.Id, homeModel.Home.Id);
        Assert.Null(homeModel.DataSource);
    }

    [Fact]
    public async Task Handle_WhenHomeHasDataSource_ResolvesDataSourceNameAndState()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var dataSourceId = Guid.NewGuid();
        var query = new GetHomesV2Query
        {
            UserId = userId,
            Page = 1,
            Size = 10
        };

        var home = new Home
        {
            Id = Guid.NewGuid(),
            OwnerId = userId,
            Name = "My Smart Home",
            DataSourceReference = new DataSourceReference
            {
                DataSourceId = dataSourceId
            }
        };

        _repositoryMock.Setup(x => x.GetHomes(userId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Home> { home });

        _sharingRepositoryMock.Setup(x => x.GetAllHomeSharingToUser(userId, HomeSharingType.Display, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<HomeSharing>());

        var responseMock = new Mock<Response<DataSourceStateResponse>>();
        responseMock.Setup(r => r.Message).Returns(new DataSourceStateResponse
        {
            Name = "Home Broker",
            State = "Connected"
        });

        _dataSourceClientMock.Setup(x => x.GetResponse<DataSourceStateResponse>(
                It.Is<DataSourceStateRequest>(req => req.DataSourceReferenceId == dataSourceId),
                It.IsAny<CancellationToken>(),
                default))
            .ReturnsAsync(responseMock.Object);

        var handler = new GetHomesV2Handler(
            _repositoryMock.Object,
            _sharingRepositoryMock.Object,
            _dataSourceClientMock.Object,
            NullLogger<GetHomesV2Handler>.Instance);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Single(result.Data);
        var homeModel = result.Data.First();
        Assert.NotNull(homeModel.DataSource);
        Assert.Equal(dataSourceId, homeModel.DataSource.Id);
        Assert.Equal("Home Broker", homeModel.DataSource.Name);
        Assert.Equal("Connected", homeModel.DataSource.State);
    }

    [Fact]
    public async Task Handle_SetsCanManageCorrectlyForOwnerAndSharings()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var ownedHome = new Home { Id = Guid.NewGuid(), OwnerId = userId, Name = "Owned Home" };
        var manageSharedHome = new Home { Id = Guid.NewGuid(), OwnerId = Guid.NewGuid(), Name = "Manage Home" };
        var displaySharedHome = new Home { Id = Guid.NewGuid(), OwnerId = Guid.NewGuid(), Name = "Display Home" };

        var query = new GetHomesV2Query { UserId = userId, Page = 1, Size = 10 };

        _repositoryMock.Setup(x => x.GetHomes(userId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Home> { ownedHome });

        var homeSharings = new List<HomeSharing>
        {
            new() { HomeId = manageSharedHome.Id, Home = manageSharedHome, UserId = userId, SharingType = HomeSharingType.Manage },
            new() { HomeId = displaySharedHome.Id, Home = displaySharedHome, UserId = userId, SharingType = HomeSharingType.Display }
        };

        _sharingRepositoryMock.Setup(x => x.GetAllHomeSharingToUser(userId, HomeSharingType.Display, It.IsAny<CancellationToken>()))
            .ReturnsAsync(homeSharings);

        var handler = new GetHomesV2Handler(
            _repositoryMock.Object,
            _sharingRepositoryMock.Object,
            _dataSourceClientMock.Object,
            NullLogger<GetHomesV2Handler>.Instance);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var models = result.Data.ToList();
        Assert.Equal(3, models.Count);

        var ownedModel = models.First(m => m.Home.Id == ownedHome.Id);
        Assert.True(ownedModel.CanManage);

        var manageModel = models.First(m => m.Home.Id == manageSharedHome.Id);
        Assert.True(manageModel.CanManage);

        var displayModel = models.First(m => m.Home.Id == displaySharedHome.Id);
        Assert.False(displayModel.CanManage);
    }

    [Fact]
    public void Validator_WhenValidQuery_ReturnsValid()
    {
        // Arrange
        var validator = new GetHomesV2Validator();
        var query = new GetHomesV2Query
        {
            UserId = Guid.NewGuid(),
            Page = 1,
            Size = 10
        };

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(-1, 5)]
    public void Validator_WhenInvalidPageOrSize_ReturnsInvalid(int page, int size)
    {
        // Arrange
        var validator = new GetHomesV2Validator();
        var query = new GetHomesV2Query
        {
            UserId = Guid.NewGuid(),
            Page = page,
            Size = size
        };

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.False(result.IsValid);
    }
}
