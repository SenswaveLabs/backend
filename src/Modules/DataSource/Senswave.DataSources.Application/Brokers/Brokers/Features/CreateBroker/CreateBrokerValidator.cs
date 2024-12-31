using FluentValidation;
using Microsoft.Extensions.Options;
using Senswave.DataSources.Domain.Brokers.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.CreateBroker;

public class CreateBrokerValidator : AbstractValidator<CreateBrokerCommand>
{
    public CreateBrokerValidator(IOptions<BrokerOptions> options)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .Length(3, 64);

        RuleFor(x => x.Url)
            .NotEmpty()
            .Must(x => Uri.IsWellFormedUriString(x, UriKind.RelativeOrAbsolute))
            .MaximumLength(1024);

        RuleFor(x => x.ClientName)
            .NotEmpty()
            .Length(1, 256);

        RuleFor(x => x.Port)
            .InclusiveBetween(1, 65535);

        if (options.Value.TestConnectionOnChange)
        {
            RuleFor(x => x.Username)
                .NotEmpty()
                .Length(1, 256);

            RuleFor(x => x.Password)
                .NotEmpty()
                .Length(1, 256);
        }

        RuleFor(x => x.ProtocolVersion)
            .NotEqual(BrokerProtocolVersion.Invalid)
            .NotEqual(BrokerProtocolVersion.Empty);
    }
}
