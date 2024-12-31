using FluentValidation;

namespace Senswave.Homes.Application.Homes.Features.CreateHome;

public class CreateHomeValidator : AbstractValidator<CreateHomeCommand>
{
    public CreateHomeValidator()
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

        RuleFor(h => h.Longitude)
            .InclusiveBetween(-180, 180)
            .When(x => x.Longitude != double.MinValue && x.Latitude != double.MinValue);

        RuleFor(h => h.Latitude)
            .InclusiveBetween(-90, 90)
            .When(x => x.Longitude != double.MinValue && x.Latitude != double.MinValue);
    }
}