using FluentValidation;
using Senswave.Devices.Application.Dashboards.Validators.Widget.Button;
using Senswave.Devices.Application.Dashboards.Validators.Widget.Radio;
using Senswave.Devices.Application.Dashboards.Validators.Widget.Switch;
using Senswave.Devices.Application.Dashboards.Validators.Widget.Text;
using Senswave.Devices.Application.Dashboards.Validators.Widget.ValueDisplay;
using Senswave.Devices.Domain.Dashboards.Enums;

namespace Senswave.Devices.Application.Dashboards.Features.PostWidget;

public class PostWidgetValidator: AbstractValidator<PostWidgetCommand>
{
    public PostWidgetValidator()
    {
        RuleFor(x => x.OwnerId)
            .NotEmpty();

        RuleFor(x => x.OperationId)
            .NotEmpty();

        RuleFor(x => x.DashboardId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .Length(3, 64);

        RuleFor(x => x.Icon)
            .Length(0, 128);

        RuleFor(x => x.WidgetType)
            .NotEqual(WidgetType.Invalid)
            .NotEqual(WidgetType.Empty);

        RuleFor(x => x.WidgetConfiguration)
            .NotEmpty()
            
            .SetValidator(new ButtonValidator<PostWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.Button, ApplyConditionTo.CurrentValidator)
            
            .SetValidator(new RadioButtonValidator<PostWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.RadioButton,ApplyConditionTo.CurrentValidator)
        
            .SetValidator(new SwitchValidator<PostWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.Switch, ApplyConditionTo.CurrentValidator)
            
            .SetValidator(new TextSenderValidator<PostWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.TextSender, ApplyConditionTo.CurrentValidator)
            
            .SetValidator(new ValueDisplayValidator<PostWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.ValueDisplay, ApplyConditionTo.CurrentValidator);

        RuleFor(x => x.Position)
            .NotEmpty();

        //TODO: Rethink boundaries system -> must be based on the dashboard columns -> separate Service for validating placing
        //TODO: 298
        RuleFor(x => x.Position.X)
            .InclusiveBetween(0, 5); // System supports columns [0,1,2,3,4,5] 

        RuleFor(x => x.Position.Y)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Position.Height)
            .GreaterThan(0);

        RuleFor(x => x.Position.Width)
            .InclusiveBetween(1, 6);
    }
}