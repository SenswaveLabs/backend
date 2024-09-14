using FluentValidation;
using Senswave.DataSources.Domain.Brokers.Brokers.Enums;

namespace Senswave.DataSources.Application.Brokers.Brokers.PatchBroker;

public class PatchBrokerValidator : AbstractValidator<PatchBrokerCommand>
{
    public PatchBrokerValidator()
    {
        RuleFor(x => x.Name)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.Name))
            .Length(3, 30)
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Description)
            .MaximumLength(512);

        RuleFor(x => x.Url)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.Url))
            .Must(x => Uri.IsWellFormedUriString(x, UriKind.RelativeOrAbsolute))
            .When(x => !string.IsNullOrWhiteSpace(x.Url))
            .MaximumLength(1024)
            .When(x => !string.IsNullOrWhiteSpace(x.Url));

        RuleFor(x => x.ClientName)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.ClientName))
            .Length(3, 30)
            .When(x => !string.IsNullOrWhiteSpace(x.ClientName));

        RuleFor(x => x.Port)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.ProtocolVersion)
            .NotEqual(BrokerProtocolVersion.Invalid);
    }
}
