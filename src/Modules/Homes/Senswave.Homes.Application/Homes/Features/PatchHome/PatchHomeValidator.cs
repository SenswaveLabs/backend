using FluentValidation;

namespace Senswave.Homes.Application.Homes.Features.PatchHome;

public class PatchHomeValidator: AbstractValidator<PatchHomeCommand>
{
    public PatchHomeValidator()
    {
        RuleFor(h => h.HomeId)
            .NotEmpty();

        RuleFor(h => h.OwnerId)
            .NotEmpty();

        RuleFor(h => h.Name)
            .Empty()
            .When(h => string.IsNullOrWhiteSpace(h.Name))
            .Length(1, 30)
            .When(h => !string.IsNullOrEmpty(h.Name));

        RuleFor(h => h.Description)
            .Length(0, 300);

        RuleFor(h => h.Icon)
            .Empty()
            .When(h => string.IsNullOrWhiteSpace(h.Icon))
            .Must(x => Uri.IsWellFormedUriString(x, UriKind.RelativeOrAbsolute))
            .MaximumLength(300)
            .When(h => !string.IsNullOrWhiteSpace(h.Icon));
        
        RuleFor(h => h.Country)
            .Empty()
            .When(h => string.IsNullOrWhiteSpace(h.Country))
            .Length(1, 50)
            .When(h => !string.IsNullOrEmpty(h.Country));
        
        RuleFor(h => h.City)
            .Empty()
            .When(h => string.IsNullOrWhiteSpace(h.City))
            .Length(1, 50)
            .When(h => !string.IsNullOrEmpty(h.City));
        
        RuleFor(h => h.Street)
            .Empty()
            .When(h => string.IsNullOrWhiteSpace(h.Street))
            .Length(1, 50)
            .When(h => !string.IsNullOrEmpty(h.Street));
        
        RuleFor(h => h.HouseNumber)
            .Empty()
            .When(h => string.IsNullOrWhiteSpace(h.HouseNumber))
            .Length(1, 10)
            .When(h => !string.IsNullOrEmpty(h.HouseNumber));

        RuleFor(h => h.Longitude)
            .InclusiveBetween(-180, 180);

        RuleFor(h => h.Latitude)
            .InclusiveBetween(-90, 90);
    }
}