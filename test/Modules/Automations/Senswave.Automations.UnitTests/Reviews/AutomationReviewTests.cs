using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Extensions;
using Xunit;

namespace Senswave.Automations.UnitTests.Reviews;

[Trait("Collection", "UnitTests")]
public class AutomationReviewTests
{
    [Fact]
    public void MarkOperationsDeletedAppendsNewNamesWithoutDuplicates()
    {
        // Arrange
        var automation = new Automation { IsEnabled = true };

        // Act
        automation.MarkOperationsDeleted(["Temperature", "Motion"]);
        automation.MarkOperationsDeleted(["Motion", "Light"]);

        // Assert
        Assert.False(automation.IsEnabled);
        Assert.Equal(AutomationReviewType.OperationDeleted, automation.ReviewType);
        Assert.Equal("Deleted operations: Temperature, Motion, Light.", automation.ReviewDescription);
    }

    [Fact]
    public void MarkOperationsDeletedKeepsDescriptionWithinMaxLength()
    {
        // Arrange
        var automation = new Automation();
        var names = Enumerable.Range(0, 100).Select(i => $"Operation with a long name {i}");

        // Act
        automation.MarkOperationsDeleted(names);

        // Assert
        Assert.Equal(Automation.ReviewDescriptionMaxLength, automation.ReviewDescription.Length);
    }
}
