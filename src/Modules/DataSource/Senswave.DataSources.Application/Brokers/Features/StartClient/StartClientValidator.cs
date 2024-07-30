using FluentValidation;

namespace Senswave.DataSources.Application.Brokers.Features.StartClient;

public class StartClientValidator : AbstractValidator<StartClientCommand>
{
    public StartClientValidator()
    {
        RuleFor(x => x.BrokerId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Username)
            .NotEmpty();

        RuleFor(x => x.Password)
            .NotEmpty();
    }
}
