using FluentValidation;

namespace Senswave.Homes.Application.Homes.Features.PatchHome;

public class PatchHomeValidator: AbstractValidator<PatchHomeCommand>
{
    public PatchHomeValidator()
    {
        RuleFor(h => h.HomeId)
            .NotEmpty();

        RuleFor(h => h.UserId)
            .NotEmpty();

        RuleFor(h => h.Name)
            .Empty()
            .When(h => string.IsNullOrWhiteSpace(h.Name))
            .Length(3, 64)
            .When(h => !string.IsNullOrEmpty(h.Name));

        RuleFor(h => h.Description)
            .Length(0, 512);

        RuleFor(h => h.Icon)
            .Empty()
            .When(h => string.IsNullOrWhiteSpace(h.Icon))
            .MaximumLength(128)
            .When(h => !string.IsNullOrWhiteSpace(h.Icon));

        RuleFor(h => h.Longitude)
            .InclusiveBetween(-180, 180);

        RuleFor(h => h.Latitude)
            .InclusiveBetween(-90, 90);
    }
}