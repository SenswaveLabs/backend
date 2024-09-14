using FluentValidation;
using Senswave.DataSources.Domain.Brokers.Brokers.Enums;

namespace Senswave.DataSources.Application.Brokers.Brokers.PostBroker;

public class PostBrokerValidator : AbstractValidator<PostBrokerCommand>
{
    public PostBrokerValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .Length(3, 64);

        RuleFor(x => x.Description)
            .Length(0, 512);

        RuleFor(x => x.Url)
            .NotEmpty()
            .Must(x => Uri.IsWellFormedUriString(x, UriKind.RelativeOrAbsolute))
            .MaximumLength(300);

        RuleFor(x => x.ClientName)
            .NotEmpty()
            .Length(1, 256);

        RuleFor(x => x.Port)
            .InclusiveBetween(1, 65535);

        RuleFor(x => x.ProtocolVersion)
            .NotEqual(BrokerProtocolVersion.Invalid)
            .NotEqual(BrokerProtocolVersion.Empty);
    }
}
