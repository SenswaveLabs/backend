using MassTransit;
using Microsoft.Extensions.Logging.Abstractions;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Devices.Infrastructure.Operations.Consumers;
using Senswave.Integration.Devices.LastOperationValue;

namespace Senswave.Devices.UnitTests.Operations.Consumers;

public class LastOperationValueConsumerTests
{
    private static readonly DateTime Now = new(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc);

    private readonly Mock<IOperationQueryRepository> _repository = new();
    private readonly Mock<ConsumeContext<LastOperationValueRequest>> _context = new();
    private readonly Guid _operationId = Guid.NewGuid();

    private LastOperationValueResponse? _response;

    public LastOperationValueConsumerTests()
    {
        _context.SetupGet(x => x.Message).Returns(new LastOperationValueRequest { OperationId = _operationId });
        _context.SetupGet(x => x.CancellationToken).Returns(CancellationToken.None);
        _context
            .Setup(x => x.RespondAsync(It.IsAny<LastOperationValueResponse>()))
            .Callback<LastOperationValueResponse>(response => _response = response)
            .Returns(Task.CompletedTask);
    }

    // The database returns values in no guaranteed order, so every position of the newest value is checked.
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task ReturnsNewestValueWhateverTheOrder(int newestIndex)
    {
        // Arrange
        List<OperationValue> values =
        [
            new() { Value = "old", ProcessedAtUtc = Now.AddMinutes(-10) },
            new() { Value = "older", ProcessedAtUtc = Now.AddMinutes(-20) },
        ];
        values.Insert(newestIndex, new() { Value = "newest", ProcessedAtUtc = Now });

        SetupOperation(new Operation { Id = _operationId, Values = values });

        // Act
        await CreateConsumer().Consume(_context.Object);

        // Assert
        Assert.NotNull(_response);
        Assert.True(_response.IsSuccess);
        Assert.Equal("newest", _response.LastValue.GetValue<string>());
    }

    [Fact]
    public async Task FailsWhenOperationHasNoValues()
    {
        // Arrange
        SetupOperation(new Operation { Id = _operationId, Values = [] });

        // Act
        await CreateConsumer().Consume(_context.Object);

        // Assert
        Assert.NotNull(_response);
        Assert.True(_response.IsFailure);
    }

    [Fact]
    public async Task FailsWhenOperationDoesNotExist()
    {
        // Arrange
        SetupOperation(null);

        // Act
        await CreateConsumer().Consume(_context.Object);

        // Assert
        Assert.NotNull(_response);
        Assert.True(_response.IsFailure);
    }

    private void SetupOperation(Operation? operation)
        => _repository
            .Setup(x => x.GetOperation(_operationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(operation);

    private LastOperationValueConsumer CreateConsumer()
        => new(_repository.Object, NullLogger<LastOperationValueConsumer>.Instance);
}
