namespace Senswave.Presentation.Api.EndTests.Unit;

[Trait("Collection", "UnitTests")]
public class EnvFileTests
{
    [Fact]
    public void Parse_ReadsKeysAndSkipsCommentsAndEmptyLines()
    {
        // Arrange
        var text = "# comment\n\nSENSWAVE_API_URL=http://localhost:7070\nNAME = value with spaces \nEMPTY=\n";

        // Act
        var values = EnvFile.Parse(text);

        // Assert
        Assert.Equal("http://localhost:7070", values["SENSWAVE_API_URL"]);
        Assert.Equal("value with spaces", values["NAME"]);
        Assert.Equal(string.Empty, values["EMPTY"]);
        Assert.Equal(3, values.Count);
    }

    [Fact]
    public void Parse_KeepsEqualsSignsInsideTheValue()
    {
        // Act
        var values = EnvFile.Parse("PASSWORD=a=b=c");

        // Assert
        Assert.Equal("a=b=c", values["PASSWORD"]);
    }
}
