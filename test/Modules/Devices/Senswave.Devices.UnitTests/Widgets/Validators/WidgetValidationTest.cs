using FluentValidation.TestHelper;
using Senswave.Devices.Domain.Dashboards.Enums;

namespace Senswave.Devices.UnitTests.Widgets.Validators;

[Trait("Collection", "UnitTests")]
public class WidgetValidationTest
{
    [Fact]
    public void ButtonWidgetValidationOk()
    {
        // Arrange
        var correctCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.Button,
            WidgetConfiguration = "{\"value\": \"value\"}"
        };

        var emptyCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.Button,
            WidgetConfiguration = ""
        };

        var wrongCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.Button,
            WidgetConfiguration = "{\"Wrong\": \"value\"}"
        };

        var validator = new TestWidgetValidator();
        
        // Act
        var correct = validator.TestValidate(correctCommand);
        var empty = validator.TestValidate(emptyCommand);
        var wrong = validator.TestValidate(wrongCommand);
        
        // Assert
        Assert.True(correct.IsValid);
        Assert.True(!empty.IsValid);
        Assert.True(!wrong.IsValid);
    }
    
    [Fact]
    public void RadioWidgetValidationOk()
    {
        // Arrange
        var correctCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.RadioButton,
            WidgetConfiguration = "{\"options\": [{\"optionName\": \"option1\",\"icon\": \"icon1\"," +
                                  "\"value\": \"1\"},{\"optionName\": \"option2\", \"icon\": \"icon2\"," +
                                  "\"value\": \"2\"}]}"
        };

        var emptyCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.RadioButton,
            WidgetConfiguration = ""
        };

        var wrongCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.RadioButton,
            WidgetConfiguration = "{\"options\": [{\"optionName\": \"option1\",\"icon\": \"icon1\"," +
                                  "\"calue\": \"1\"},{\"optionName\": \"option2\", \"icon\": \"icon2\"," +
                                  "\"value\": \"2\"}]}"
        };

        var validator = new TestWidgetValidator();
        
        // Act
        var correct = validator.TestValidate(correctCommand);
        var empty = validator.TestValidate(emptyCommand);
        var wrong = validator.TestValidate(wrongCommand);
        
        // Assert
        Assert.True(correct.IsValid);
        Assert.True(!empty.IsValid);
        Assert.True(!wrong.IsValid);
    }
    
    [Fact]
    public void SwitchWidgetValidationOk()
    {
        // Arrange
        var correctCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.Switch,
            WidgetConfiguration = "{\"onValue\": \"on\",\"offValue\": \"off\"}"
        };

        var emptyCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.Switch,
            WidgetConfiguration = ""
        };

        var wrongCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.Switch,
            WidgetConfiguration = "{\"onVale\": \"on\",\"offValue\": \"off\"}"
        };

        var validator = new TestWidgetValidator();
        
        // Act
        var correct = validator.TestValidate(correctCommand);
        var empty = validator.TestValidate(emptyCommand);
        var wrong = validator.TestValidate(wrongCommand);
        
        // Assert
        Assert.True(correct.IsValid);
        Assert.True(!empty.IsValid);
        Assert.True(!wrong.IsValid);
    }
    
    [Fact]
    public void TextSenderWidgetValidationOk()
    {
        // Arrange
        var correctCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.TextSender,
            WidgetConfiguration = "{\"defaultPayload\": \"default\"}"
        };

        var emptyCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.TextSender,
            WidgetConfiguration = ""
        };

        var wrongCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.TextSender,
            WidgetConfiguration = "{\"d\": \"default\"}"
        };

        var validator = new TestWidgetValidator();
        
        // Act
        var correct = validator.TestValidate(correctCommand);
        var empty = validator.TestValidate(emptyCommand);
        var wrong = validator.TestValidate(wrongCommand);
        
        // Assert
        Assert.True(correct.IsValid);
        Assert.True(!empty.IsValid);
        Assert.True(!wrong.IsValid);
    }
    
    [Fact]
    public void ValueDisplayWidgetValidationOk()
    {
        // Arrange
        var correctCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.ValueDisplay,
            WidgetConfiguration = "{\"defaultDisplay\": \"default\"}"
        };

        var emptyCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.ValueDisplay,
            WidgetConfiguration = ""
        };

        var wrongCommand = new TestWidgetCommand
        {
            WidgetType = WidgetType.ValueDisplay,
            WidgetConfiguration = "{\"d\": \"default\"}"
        };

        var validator = new TestWidgetValidator();
        
        // Act
        var correct = validator.TestValidate(correctCommand);
        var empty = validator.TestValidate(emptyCommand);
        var wrong = validator.TestValidate(wrongCommand);
        
        // Assert
        Assert.True(correct.IsValid);
        Assert.True(!empty.IsValid);
        Assert.True(!wrong.IsValid);
    }

    [Fact]
    public void TooLongValues()
    {
        // Arrange
        var longValueDisplay = new TestWidgetCommand
        {
            WidgetType = WidgetType.ValueDisplay,
            WidgetConfiguration = "{\"defaultDisplay\": \"CJKFKIRJDLERPGFOPRNLFMENEFEMGRJLQDEEHRCKLJNQEQGFGJDRRRPGRNQINFNNPFFFGPKKQJEHRHGQKIDJHRCNMDDLLPFNLHKFN\"}"
        };
        var longTextSender = new TestWidgetCommand
        {
            WidgetType = WidgetType.TextSender,
            WidgetConfiguration = "{\"defaultPayload\": \"CJKFKIRJDLERPGFOPRNLFMENEFEMGRJLQDEEHRCKLJNQEQGFGJDRRRPGRNQINFNNPFFFGPKKQJEHRHGQKIDJHRCNMDDLLPFNLHKFN\"}"
        };
        
        var longSwitch = new TestWidgetCommand
        {
            WidgetType = WidgetType.Switch,
            WidgetConfiguration = "{\"onValue\": \"CJKFKIRJDLERPGFOPRNLFMENEFEMGRJLQDEEHRCKLJNQEQGFGJDRRRPGRNQINFNNPFFFGPKKQJEHRHGQKIDJHRCNMDDLLPFNLHKFN\",\"offValue\": \"off\"}"
        };
        
        var longRadio = new TestWidgetCommand
        {
            WidgetType = WidgetType.RadioButton,
            WidgetConfiguration = "{\"options\": [{\"optionName\": \"option1\",\"icon\": \"icon1\"," +
                                  "\"value\": \"CJKFKIRJDLERPGFOPRNLFMENEFEMGRJLQDEEHRCKLJNQEQGFGJDRRRPGRNQINFNNPFFFGPKKQJEHRHGQKIDJHRCNMDDLLPFNLHKFN\"},{\"optionName\": \"option2\", \"icon\": \"icon2\"," +
                                  "\"value\": \"2\"}]}"
        };
        var longButton = new TestWidgetCommand
        {
            WidgetType = WidgetType.Button,
            WidgetConfiguration = "{\"value\": \"CJKFKIRJDLERPGFOPRNLFMENEFEMGRJLQDEEHRCKLJNQEQGFGJDRRRPGRNQINFNNPFFFGPKKQJEHRHGQKIDJHRCNMDDLLPFNLHKFN\"}"
        };
        
        var validator = new TestWidgetValidator();

        // Act
        var tooLongDisplay = validator.TestValidate(longValueDisplay);
        var tooLongTextSender = validator.TestValidate(longTextSender);
        var tooLongSwitch = validator.TestValidate(longSwitch);
        var tooLongRadio = validator.TestValidate(longRadio);
        var tooLongButton = validator.TestValidate(longButton);
        
        // Assert
        Assert.True(!tooLongDisplay.IsValid);
        Assert.True(!tooLongTextSender.IsValid);
        Assert.True(!tooLongSwitch.IsValid);
        Assert.True(!tooLongRadio.IsValid);
        Assert.True(!tooLongButton.IsValid);
        
    }
}