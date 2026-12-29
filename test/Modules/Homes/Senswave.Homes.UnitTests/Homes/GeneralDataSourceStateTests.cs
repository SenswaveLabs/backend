using Senswave.Homes.Api.Homes.Features.GetHomeDataSourceState;

namespace Senswave.Homes.UnitTests.Homes;

[Trait("Collection", "UnitTests")]
public class GeneralDataSourceStateTests
{
    [Theory]
    [InlineData("Working", "Working")]
    [InlineData("Working", "Working", "Working")]
    [InlineData("Restarting", "Working", "Restarting")]
    [InlineData("NotStarted", "Restarting", "NotStarted")]
    [InlineData("Stopped", "NotStarted", "Stopped", "Working")]
    [InlineData("Stopped", "Empty", "Stopped")]
    [InlineData("Empty", "Working", "Empty")]
    [InlineData("Empty", "Working", "Invalid")]
    [InlineData("Empty")]
    public void GeneralStateIsTheWorstState(string expected, params string[] states)
    {
        // Act
        var state = states.ToGeneralState();

        // Assert
        Assert.Equal(expected, state);
    }
}
