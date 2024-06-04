using FluentValidation;

namespace Senswave.DataSources.Application.Connection.Features.StartConnection;

public class StartConnectionValidator : AbstractValidator<StartConnectionCommand>
{
    public StartConnectionValidator()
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
