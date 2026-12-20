using Senswave.Automations.Domain;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Results;
using Senswave.Automations.Domain.Results.Types.Operation;
using System.Text.Json.Nodes;
using Xunit;

namespace Senswave.Automations.UnitTests.Results;

[Trait("Collection", "UnitTests")]
public class OperationResultTests
{
    private static readonly ResultFactory Factory = new();

    public static TheoryData<JsonValue> TypedValues =>
    [
        JsonValue.Create(true),
        JsonValue.Create(50),
        JsonValue.Create(20.5),
        JsonValue.Create("Eco"),
    ];

    private static AutomationResult Entity(Guid? operationId, JsonObject configuration) => new()
    {
        Type = ResultType.Operation,
        OperationId = operationId,
        Configuration = configuration
    };

    [Theory]
    [MemberData(nameof(TypedValues))]
    public async Task KeepsTypedValue(JsonValue value)
    {
        // Arrange
        var entity = Entity(Guid.NewGuid(), new JsonObject { ["value"] = value.DeepClone() });

        // Act
        var result = Factory.Create(entity);

        // Assert
        Assert.True(result.IsSuccess);
        var operationResult = Assert.IsType<OperationResult>(result.Data);
        Assert.Equal(value.GetValueKind(), operationResult.Value.GetValueKind());
        Assert.Equal(value.ToJsonString(), operationResult.Value.ToJsonString());
        Assert.True((await operationResult.Validate(CancellationToken.None)).IsSuccess);
        Assert.Single(operationResult.ValuesToCheck);
    }

    [Fact]
    public async Task RequiresOperation()
    {
        var result = Factory.Create(Entity(null, new JsonObject { ["value"] = true }));
        Assert.True(result.IsSuccess);
        Assert.True((await result.Data.Validate(CancellationToken.None)).IsFailure);
    }

    [Fact]
    public async Task RejectsTextLongerThanATextOperationAccepts()
    {
        var value = new string('a', AutomationValueLimits.MaxTextLength + 1);
        var result = Factory.Create(Entity(Guid.NewGuid(), new JsonObject { ["value"] = value }));
        Assert.True(result.IsSuccess);
        Assert.True((await result.Data.Validate(CancellationToken.None)).IsFailure);
    }

    [Fact]
    public async Task RequiresValue()
    {
        var result = Factory.Create(Entity(Guid.NewGuid(), []));
        Assert.True(result.IsSuccess);
        Assert.True((await result.Data.Validate(CancellationToken.None)).IsFailure);
    }
}
