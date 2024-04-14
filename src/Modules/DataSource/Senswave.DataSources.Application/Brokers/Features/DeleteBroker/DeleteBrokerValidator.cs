using FluentValidation;

namespace Senswave.DataSources.Application.Brokers.Features.DeleteBroker;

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