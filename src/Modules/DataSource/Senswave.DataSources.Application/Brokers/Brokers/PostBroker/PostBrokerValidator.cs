using FluentValidation;
using Senswave.DataSources.Domain.Brokers.Brokers.Enums;

namespace Senswave.DataSources.Application.Brokers.Brokers.PostBroker;

public class PostBrokerValidator : AbstractValidator<PostBrokerCommand>
{
    public PostBrokerValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .Length(3, 30);

        RuleFor(x => x.Description)
            .Length(0, 300);

        RuleFor(x => x.Url)
            .NotEmpty()
            .Must(x => Uri.IsWellFormedUriString(x, UriKind.RelativeOrAbsolute))
            .MaximumLength(300);

        RuleFor(x => x.ClientName)
            .NotEmpty()
            .Length(3, 30);

        RuleFor(x => x.Port)
            .GreaterThan(0);

        RuleFor(x => x.ProtocolVersion)
            .NotEqual(BrokerProtocolVersion.Invalid)
            .NotEqual(BrokerProtocolVersion.Empty);
    }
}
