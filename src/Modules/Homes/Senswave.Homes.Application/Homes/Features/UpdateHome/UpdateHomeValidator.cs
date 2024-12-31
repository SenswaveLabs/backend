using FluentValidation;

namespace Senswave.Homes.Application.Homes.Features.UpdateHome;

public class UpdateHomeValidator : AbstractValidator<UpdateHomeCommand>
{
    public UpdateHomeValidator()
    {
        RuleFor(h => h.HomeId)
            .NotEmpty();

        RuleFor(h => h.UserId)
            .NotEmpty();

        RuleFor(h => h.Name)
            .Length(3, 64)
            .When(h => !string.IsNullOrEmpty(h.Name));

        RuleFor(h => h.Description)
            .Length(0, 512);

        RuleFor(h => h.Icon)
            .MaximumLength(128)
            .When(h => !string.IsNullOrWhiteSpace(h.Icon));

        RuleFor(h => h.Longitude)
            .InclusiveBetween(-180, 180)
            .When(x => x.Longitude != double.MinValue && !x.RemoveLocalization);

        RuleFor(h => h.Latitude)
            .InclusiveBetween(-90, 90)
            .When(x => x.Latitude != double.MinValue && !x.RemoveLocalization);
    }
}