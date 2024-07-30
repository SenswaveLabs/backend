using FluentValidation;

namespace Senswave.DataSources.Application.Brokers.Features.StopClient;

public class StopClientValidator : AbstractValidator<StopClientCommand>
{
    public StopClientValidator()
    {
        RuleFor(x => x.BrokerId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
