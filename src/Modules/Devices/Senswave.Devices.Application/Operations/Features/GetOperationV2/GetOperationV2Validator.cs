namespace Senswave.Devices.Application.Operations.Features.GetOperationV2;

public class GetOperationV2Validator : AbstractValidator<GetOperationV2Query>
{
    public GetOperationV2Validator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.OperationId)
            .NotEmpty();
    }
}
