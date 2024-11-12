using FluentValidation;
using Senswave.Devices.Application.Dashboards.Validators.Widget.Button;
using Senswave.Devices.Application.Dashboards.Validators.Widget.Radio;
using Senswave.Devices.Application.Dashboards.Validators.Widget.Switch;
using Senswave.Devices.Application.Dashboards.Validators.Widget.Text;
using Senswave.Devices.Application.Dashboards.Validators.Widget.ValueDisplay;
using Senswave.Devices.Domain.Dashboards.Enums;

namespace Senswave.Devices.UnitTests.Widgets.Validators;

public class TestWidgetValidator: AbstractValidator<TestWidgetCommand>
{
    public TestWidgetValidator()
    {
        RuleFor(x => x.WidgetConfiguration)
            .NotEmpty()
            .SetValidator(new ButtonValidator<TestWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.Button, ApplyConditionTo.CurrentValidator)
            
            .SetValidator(new RadioButtonValidator<TestWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.RadioButton,ApplyConditionTo.CurrentValidator)
        
            .SetValidator(new SwitchValidator<TestWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.Switch, ApplyConditionTo.CurrentValidator)
            
            .SetValidator(new TextSenderValidator<TestWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.TextSender, ApplyConditionTo.CurrentValidator)
            
            .SetValidator(new ValueDisplayValidator<TestWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.ValueDisplay, ApplyConditionTo.CurrentValidator);
    }
}