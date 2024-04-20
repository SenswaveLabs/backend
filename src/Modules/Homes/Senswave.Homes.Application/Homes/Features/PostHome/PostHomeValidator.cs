using FluentValidation;

namespace Senswave.Homes.Application.Homes.Features.PostHome;

public class PostHomeValidator: AbstractValidator<PostHomeCommand>
{
    public PostHomeValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .Length(1, 30);

        RuleFor(x => x.Description)
            .NotEmpty()
            .Length(0, 300);

        RuleFor(x => x.OwnerId)
            .NotEmpty();

        RuleFor(x => x.Icon)
            .NotEmpty()
            .Must(x => Uri.IsWellFormedUriString(x, UriKind.RelativeOrAbsolute)) // Icon is the uri to picture
            .MaximumLength(300);

        RuleFor(x => x.Country)
            .NotEmpty()
            .Length(0, 50);

        RuleFor(x => x.City)
            .NotEmpty()
            .Length(0, 50);

        RuleFor(x => x.Street)
            .NotEmpty()
            .Length(0, 50);

        RuleFor(x => x.HouseNumber)
            .NotEmpty()
            .Length(0, 10);

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180);
    }
}