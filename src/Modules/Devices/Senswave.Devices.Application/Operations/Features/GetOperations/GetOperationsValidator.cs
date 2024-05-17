using FluentValidation;

namespace Senswave.Devices.Application.Operations.Features.GetOperations;

public class GetOperationsValidator: AbstractValidator<GetOperationsQuery>
{
    public GetOperationsValidator()
    {
        RuleFor(o => o.UserId)
            .NotEmpty();

        RuleFor(o => o.DeviceId)
            .NotEmpty();

        RuleFor(o => o.Page)
            .GreaterThan(0);

        RuleFor(o => o.Size)
            .GreaterThan(0);
    }
}