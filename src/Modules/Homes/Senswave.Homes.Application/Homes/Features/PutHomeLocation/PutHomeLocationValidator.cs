using FluentValidation;

namespace Senswave.Homes.Application.Homes.Features.PutHomeLocation;

public class PutHomeLocationValidator: AbstractValidator<PutHomeLocationCommand>
{
    public PutHomeLocationValidator()
    {
        RuleFor(x => x.HomeId)
            .NotEmpty();

        RuleFor(x => x.OwnerId)
            .NotEmpty();
        
        RuleFor(x => x.Country)
            .Length(0, 256);

        RuleFor(x => x.City)
            .Length(0, 256);

        RuleFor(x => x.Street)
            .Length(0, 256);

        RuleFor(x => x.HouseNumber)
            .Length(0, 256);

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180);
    }
}