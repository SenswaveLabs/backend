using FluentValidation;

namespace Senswave.DataSources.Application.Connection.Features.StopConnection;

public class StopConnectionValidator : AbstractValidator<StopConnectionCommand>
{
    public StopConnectionValidator()
    {
        RuleFor(x => x.BrokerId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
