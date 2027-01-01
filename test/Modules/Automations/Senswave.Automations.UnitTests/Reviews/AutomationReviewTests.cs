using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Extensions;
using Senswave.Automations.Domain.Reviews;
using Xunit;

namespace Senswave.Automations.UnitTests.Reviews;

[Trait("Collection", "UnitTests")]
public class AutomationReviewTests
{
    private static readonly Guid Temperature = Guid.NewGuid();
    private static readonly Guid Motion = Guid.NewGuid();
    private static readonly Guid Light = Guid.NewGuid();

    [Fact]
    public void RemovesTheOperationFromEveryPartAndNamesItOnce()
    {
        var automation = AutomationWith(Temperature, Light);

        var changed = automation.RemoveOperations(Deleted(Temperature, "Temperature"));

        Assert.True(changed);
        Assert.Equal(Light, Assert.Single(automation.Triggers).OperationId);
        Assert.Equal(Light, Assert.Single(automation.Conditions).OperationId);
        Assert.Equal(Light, Assert.Single(automation.Results).OperationId);
        Assert.False(automation.IsEnabled);
        Assert.Equal(AutomationReviewType.OperationDeleted, automation.Review.Type);
        Assert.Equal(["Temperature"], automation.Review.DeletedOperations);
    }

    [Fact]
    public void RemovesEveryConditionAndResultOfTheOperation()
    {
        var automation = AutomationWith(Temperature, Temperature, Light);

        automation.RemoveOperations(Deleted(Temperature, "Temperature"));

        Assert.Equal(Light, Assert.Single(automation.Conditions).OperationId);
        Assert.Equal(Light, Assert.Single(automation.Results).OperationId);
        Assert.Equal(["Temperature"], automation.Review.DeletedOperations);
    }

    [Fact]
    public void OperationThatIsNotUsedChangesNothing()
    {
        var automation = AutomationWith(Light);

        var changed = automation.RemoveOperations(Deleted(Temperature, "Temperature"));

        Assert.False(changed);
        Assert.Single(automation.Triggers);
        Assert.Single(automation.Conditions);
        Assert.Single(automation.Results);
        Assert.True(automation.IsEnabled);
        Assert.Equal(AutomationReviewType.None, automation.Review.Type);
        Assert.Empty(automation.Review.DeletedOperations);
    }

    [Fact]
    public void NamesOnlyTheUsedOperations()
    {
        var automation = AutomationWith(Temperature, Light);

        automation.RemoveOperations(new Dictionary<Guid, string> { [Temperature] = "Temperature", [Motion] = "Motion" });

        Assert.Equal(["Temperature"], automation.Review.DeletedOperations);
    }

    [Fact]
    public void SecondDeletedOperationAddsItsName()
    {
        var automation = AutomationWith(Temperature, Motion, Light);

        automation.RemoveOperations(Deleted(Temperature, "Temperature"));
        automation.RemoveOperations(Deleted(Motion, "Motion"));

        Assert.Equal(["Temperature", "Motion"], automation.Review.DeletedOperations);
    }

    [Fact]
    public void DisabledAutomationAlsoGetsTheReview()
    {
        var automation = AutomationWith(Temperature);
        automation.IsEnabled = false;

        var changed = automation.RemoveOperations(Deleted(Temperature, "Temperature"));

        Assert.True(changed);
        Assert.False(automation.IsEnabled);
        Assert.Equal(AutomationReviewType.OperationDeleted, automation.Review.Type);
    }

    [Fact]
    public void EnablingClearsTheReview()
    {
        var automation = AutomationWith(Temperature, Light);
        automation.RemoveOperations(Deleted(Temperature, "Temperature"));

        automation.SetEnabled(true);

        Assert.True(automation.IsEnabled);
        Assert.Equal(AutomationReviewType.None, automation.Review.Type);
        Assert.Empty(automation.Review.DeletedOperations);
    }

    [Fact]
    public void DisablingKeepsTheReview()
    {
        var automation = AutomationWith(Temperature, Light);
        automation.RemoveOperations(Deleted(Temperature, "Temperature"));

        automation.SetEnabled(false);

        Assert.False(automation.IsEnabled);
        Assert.Equal(["Temperature"], automation.Review.DeletedOperations);
    }

    [Fact]
    public void DescriptionNamesTheDeletedOperations()
    {
        Assert.Equal(string.Empty, AutomationReview.None.ToDescription());
        Assert.Equal("Deleted operations: Temperature, Motion.",
            AutomationReview.None.AddDeletedOperations(["Temperature", "Motion"]).ToDescription());
    }

    private static Dictionary<Guid, string> Deleted(Guid operationId, string name) => new() { [operationId] = name };

    private static Automation AutomationWith(params Guid[] operationIds) => new()
    {
        Triggers = [.. operationIds.Distinct().Select(id => new AutomationTrigger { Type = TriggerType.Operation, OperationId = id })],
        Conditions = [.. operationIds.Select(id => new AutomationCondition { Type = ConditionType.Boolean, OperationId = id })],
        Results = [.. operationIds.Select(id => new AutomationResult { Type = ResultType.Operation, OperationId = id })]
    };
}
