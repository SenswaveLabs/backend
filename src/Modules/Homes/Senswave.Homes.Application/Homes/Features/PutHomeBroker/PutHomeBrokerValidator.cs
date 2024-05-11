using FluentValidation;
namespace Senswave.Homes.Application.Homes.Features.PutHomeBroker;

public class PutHomeBrokerValidator : AbstractValidator<PutHomeBrokerCommand>
{
    public PutHomeBrokerValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.HomeId)
            .NotEmpty();

        RuleFor(x => x.BrokerId)
            .NotEmpty();
    }
}
