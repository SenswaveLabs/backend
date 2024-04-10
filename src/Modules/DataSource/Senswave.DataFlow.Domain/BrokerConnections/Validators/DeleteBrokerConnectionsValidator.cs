using FluentValidation;
using Senswave.DataSources.Domain.BrokerConnections.Commands;

namespace Senswave.DataSources.Domain.BrokerConnections.Validators;

public class DeleteBrokerConnectionsValidator: AbstractValidator<DeleteBrokerConnectionCommand>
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