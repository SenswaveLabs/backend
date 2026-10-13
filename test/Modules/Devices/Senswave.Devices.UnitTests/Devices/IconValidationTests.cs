using Senswave.Devices.Application.Devices.Features.CreateDevice;

namespace Senswave.Devices.UnitTests.Devices;

public class IconValidationTests
{
    [Theory]
    [InlineData("bulb-outline")]
    [InlineData("hardware-chip-outline")]
    [InlineData("plug-outline")]
    public void CreateAcceptsSupportedIcon(string icon)
    {
        var result = new CreateDeviceValidator().Validate(new CreateDeviceCommand
        {
            UserId = Guid.NewGuid(),
            HomeId = Guid.NewGuid(),
            Name = "Test device",
            Icon = icon
        });

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("home-outline")]
    [InlineData("made-up-icon")]
    [InlineData("BULB-OUTLINE")]
    [InlineData("")]
    [InlineData(null)]
    public void CreateRejectsUnsupportedIcon(string? icon)
    {
        var result = new CreateDeviceValidator().Validate(new CreateDeviceCommand
        {
            UserId = Guid.NewGuid(),
            HomeId = Guid.NewGuid(),
            Name = "Test device",
            Icon = icon!
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == "Icon");
    }
}