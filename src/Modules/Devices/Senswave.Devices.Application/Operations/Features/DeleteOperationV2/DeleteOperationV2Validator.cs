namespace Senswave.Devices.Application.Operations.Features.DeleteOperationV2;

public class DeleteOperationV2Validator : AbstractValidator<DeleteOperationV2Command>
{
    public DeleteOperationV2Validator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();
        RuleFor(x => x.OperationId)
            .NotEmpty();
    }
}
