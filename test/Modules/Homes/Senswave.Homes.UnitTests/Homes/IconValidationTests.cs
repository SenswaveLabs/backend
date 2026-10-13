using Senswave.Homes.Application.Homes.Features.CreateHome;

namespace Senswave.Homes.UnitTests.Homes;

public class IconValidationTests
{
    [Theory]
    [InlineData("home-outline")]
    [InlineData("home")]
    [InlineData("business-outline")]
    public void CreateAcceptsExistingClientDefaults(string icon)
    {
        var result = new CreateHomeValidator().Validate(new CreateHomeCommand
        {
            UserId = Guid.NewGuid(),
            Name = "Test home",
            Icon = icon
        });

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("bulb-outline")]
    [InlineData("made-up-icon")]
    [InlineData("HOME-OUTLINE")]
    [InlineData("")]
    [InlineData(null)]
    public void CreateRejectsUnsupportedIcon(string? icon)
    {
        var result = new CreateHomeValidator().Validate(new CreateHomeCommand
        {
            UserId = Guid.NewGuid(),
            Name = "Test home",
            Icon = icon!
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == "Icon");
    }
}