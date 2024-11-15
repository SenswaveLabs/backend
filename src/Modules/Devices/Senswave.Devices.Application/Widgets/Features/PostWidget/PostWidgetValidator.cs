using FluentValidation;
using Senswave.Devices.Domain.Widgets.Enums;

namespace Senswave.Devices.Application.Widgets.Features.PostWidget;

public class PostWidgetValidator : AbstractValidator<PostWidgetCommand>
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