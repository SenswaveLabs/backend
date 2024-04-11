using FluentValidation;
using Senswave.DataSources.Application.Brokers.Commands;

namespace Senswave.DataSources.Application.Brokers.Validators;

public class DeleteBrokerConnectionsValidator : AbstractValidator<DeleteBrokerCommand>
{
    public DeleteBrokerConnectionsValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("BrokerConnection id can not be empty");

        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User Id can not be empty");
    }
}