using FluentValidation;

namespace Senswave.DataSources.Application.Brokers.Features.PutBrokerCredentials;

public class PutBrokerCredentialsValidator : AbstractValidator<PutBrokerCredentialsCommand>
{
    public PutBrokerCredentialsValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .Length(3, 30);

        RuleFor(x => x.Password)
            .NotEmpty()
            .Length(3, 30);
    }
}
