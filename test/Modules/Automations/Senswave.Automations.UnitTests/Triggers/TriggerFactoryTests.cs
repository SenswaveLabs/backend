using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Extensions;
using Senswave.Automations.Domain.Triggers;
using Senswave.Automations.Domain.Triggers.Types.Operation;
using System.Text.Json.Nodes;
using Xunit;

namespace Senswave.Automations.UnitTests.Triggers;

[Trait("Collection", "UnitTests")]
public class TriggerFactoryTests
{
    private static readonly TriggerFactory Factory = new();

    [Theory]
    [InlineData(TriggerType.Invalid)]
    [InlineData(TriggerType.Empty)]
    public void RejectsUnknownTypes(TriggerType type)
    {
        var entity = new AutomationTrigger { Type = type, OperationId = Guid.NewGuid() };
        Assert.True(Factory.Create(entity).IsFailure);
    }

    [Fact]
    public void CreatesOperationTrigger()
    {
        var entity = new AutomationTrigger { Type = TriggerType.Operation, OperationId = Guid.NewGuid() };
        var result = Factory.Create(entity);

        Assert.True(result.IsSuccess);
        Assert.Equal(TriggerType.Operation, result.Data.Type);
        Assert.Equal(entity.OperationId, Assert.IsType<OperationTrigger>(result.Data).OperationId);
    }

    [Fact]
    public async Task InitializesValidTriggerAndRoundTrips()
    {
        var operationId = Guid.NewGuid();
        var result = await Factory.TryInitialize(TriggerType.Operation, operationId, [], CancellationToken.None);

        Assert.True(result.IsSuccess);
        var entity = result.Data.ToEntity();
        Assert.Equal(TriggerType.Operation, entity.Type);
        Assert.Equal(operationId, entity.OperationId);
        Assert.Empty(entity.Configuration);
    }

    [Fact]
    public async Task IgnoresUnknownConfigurationProperties()
    {
        var result = await Factory.TryInitialize(TriggerType.Operation, Guid.NewGuid(),
            new JsonObject { ["other"] = 1 }, CancellationToken.None);
        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task InitializeFailsWithoutValidOperation(bool emptyGuid)
    {
        var result = await Factory.TryInitialize(TriggerType.Operation, emptyGuid ? Guid.Empty : null,
            [], CancellationToken.None);
        Assert.True(result.IsFailure);
    }

    [Fact]
    public void RejectsMalformedConfiguration()
    {
        var entity = new AutomationTrigger { Type = TriggerType.Operation, OperationId = Guid.NewGuid(), Configuration = null! };
        Assert.True(Factory.Create(entity).IsFailure);
    }

    [Theory]
    [InlineData("Operation", TriggerType.Operation)]
    [InlineData("", TriggerType.Empty)]
    [InlineData("Nope", TriggerType.Invalid)]
    public void MapsTriggerType(string value, TriggerType expected) => Assert.Equal(expected, value.ToTriggerType());
}
