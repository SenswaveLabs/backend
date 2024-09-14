using FluentValidation;
using Senswave.Devices.Application.Dashboards.Features.PostWidget;
using Senswave.Devices.Application.Dashboards.Validators.Widget.Button;
using Senswave.Devices.Application.Dashboards.Validators.Widget.Radio;
using Senswave.Devices.Application.Dashboards.Validators.Widget.Switch;
using Senswave.Devices.Application.Dashboards.Validators.Widget.Text;
using Senswave.Devices.Application.Dashboards.Validators.Widget.ValueDisplay;
using Senswave.Devices.Domain.Enums;

namespace Senswave.Devices.Application.Dashboards.Features.PatchWidget;

public class PatchWidgetValidator: AbstractValidator<PatchWidgetCommand>
{
    public PatchWidgetValidator()
    {
        RuleFor(x => x.WidgetId)
            .NotEmpty();

        RuleFor(x => x.OwnerId)
            .NotEmpty();

        RuleFor(x => x.DashboardId)
            .NotEmpty();

        RuleFor(x => x.OperationId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.Name))
            .Length(3, 64)
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Icon)
            .Length(0, 128);

        RuleFor(x => x.WidgetType)
            .NotEmpty()
            .IsInEnum();
        
        RuleFor(x => x.WidgetConfiguration)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.WidgetConfiguration), ApplyConditionTo.CurrentValidator)
            
            .SetValidator(new ButtonValidator<PatchWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.Button, ApplyConditionTo.CurrentValidator)
            
            .SetValidator(new RadioButtonValidator<PatchWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.RadioButton,ApplyConditionTo.CurrentValidator)
        
            .SetValidator(new SwitchValidator<PatchWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.Switch, ApplyConditionTo.CurrentValidator)
            
            .SetValidator(new TextSenderValidator<PatchWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.TextSender, ApplyConditionTo.CurrentValidator)
            
            .SetValidator(new ValueDisplayValidator<PatchWidgetCommand>())
            .When(x => x.WidgetType == WidgetType.ValueDisplay, ApplyConditionTo.CurrentValidator);
        
        RuleFor(x => x.Position.X)
            .InclusiveBetween(-1, 5); // -1 means that it should not be changed

        RuleFor(x => x.Position.Y)
            .GreaterThanOrEqualTo(-1); // -1 means that it should not be changed

        RuleFor(x => x.Position.Height)
            .GreaterThanOrEqualTo(0); // 0 means that it should not be changed

        RuleFor(x => x.Position.Width)
            .InclusiveBetween(0, 6); // 0 means that is should not be changed
    }
}