using Senswave.Automations.Domain.Enums;
using System.Text.Json.Nodes;
using Xunit;
using static Senswave.Automations.UnitTests.Conditions.ConditionTestData;

namespace Senswave.Automations.UnitTests.Conditions;

[Trait("Collection", "UnitTests")]
public class ConditionFactoryTests
{
    [Theory]
    [InlineData(ConditionType.Invalid)]
    [InlineData(ConditionType.Empty)]
    public void RejectsUnknownTypes(ConditionType type)
    {
        Assert.True(Factory.Create(Entity(type, new JsonObject { ["value"] = true })).IsFailure);
    }

    [Fact]
    public void RejectsUnreadableConfiguration()
    {
        Assert.True(Factory.Create(Entity(ConditionType.Boolean, new JsonObject { ["value"] = "yes" })).IsFailure);
    }

    [Fact]
    public async Task InitializesValidConditionAsEntity()
    {
        // Arrange
        var operationId = Guid.NewGuid();

        // Act
        var result = await Factory.TryInitialize(operationId, ConditionType.Number,
            new JsonObject { ["min"] = 1, ["max"] = 2 }, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var entity = result.Data.ToEntity();
        Assert.Equal(operationId, entity.OperationId);
        Assert.Equal(ConditionType.Number, entity.Type);
        Assert.Equal(2, entity.Configuration["max"]!.GetValue<int>());
    }

    [Fact]
    public async Task InitializeFailsForInvalidConfiguration()
    {
        var result = await Factory.TryInitialize(Guid.NewGuid(), ConditionType.Number,
            new JsonObject { ["min"] = 2, ["max"] = 1 }, CancellationToken.None);
        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task InitializeFailsForEmptyOperation()
    {
        var result = await Factory.TryInitialize(Guid.Empty, ConditionType.Boolean,
            new JsonObject { ["value"] = true }, CancellationToken.None);
        Assert.True(result.IsFailure);
    }
}
