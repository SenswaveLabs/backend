using FluentValidation;

namespace Senswave.Devices.Application.Operations.Features.GetOperations;

public class GetOperationsValidator: AbstractValidator<GetOperationsQuery>
{
    public GetOperationsValidator()
    {
        RuleFor(o => o.UserId)
            .NotEmpty();

        RuleFor(o => o.HomeId)
            .NotEmpty();
    }
}