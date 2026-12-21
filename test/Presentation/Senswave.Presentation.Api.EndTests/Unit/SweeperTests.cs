using static Senswave.Presentation.Api.EndTests.Infrastructure.Sweeper;

namespace Senswave.Presentation.Api.EndTests.Unit;

[Trait("Collection", "UnitTests")]
public class SweeperTests
{
    [Fact]
    public void Matching_KeepsOnlyNamesThatStartWithThePrefix()
    {
        // Arrange
        var leftover = Home("e2e-run-home-1a2b3c");
        var sharedLeftover = Home("e2e-run-home-4d5e6f", isOwner: false);
        SweptHome[] homes =
        [
            leftover,
            sharedLeftover,
            Home("My home"),
            Home("e2e-upgrade-home-1a2b3c"),
            Home("E2E-RUN-home-1a2b3c"),
            Home("home e2e-run-1a2b3c"),
            Home(" e2e-run-home-1a2b3c"),
            Home("e2e-run"),
            Home(string.Empty),
        ];

        // Act
        var matching = Matching(homes, "e2e-run-");

        // Assert
        Assert.Equal([leftover, sharedLeftover], matching);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Matching_RefusesAnEmptyPrefix(string prefix)
    {
        // Act
        var exception = Record.Exception(() => Matching([Home("My home")], prefix));

        // Assert
        Assert.IsType<ArgumentException>(exception);
    }

    private static SweptHome Home(string name, bool isOwner = true) => new(Guid.NewGuid(), name, isOwner);
}
