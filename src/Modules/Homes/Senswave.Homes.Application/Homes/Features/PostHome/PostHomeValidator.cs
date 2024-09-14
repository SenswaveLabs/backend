using FluentValidation;

namespace Senswave.Homes.Application.Homes.Features.PostHome;

public class PostHomeValidator: AbstractValidator<PostHomeCommand>
{
    public PostHomeValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .Length(1, 64);

        RuleFor(x => x.Description)
            .Length(0, 512);

        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Icon)
            .NotEmpty()
            .MaximumLength(128);

        RuleFor(x => x.Country)
            .NotEmpty()
            .Length(0, 256);

        RuleFor(x => x.City)
            .NotEmpty()
            .Length(0, 256);

        RuleFor(x => x.Street)
            .NotEmpty()
            .Length(0, 256);

        RuleFor(x => x.HouseNumber)
            .NotEmpty()
            .Length(0, 256);

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180);
    }
}