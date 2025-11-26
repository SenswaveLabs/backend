namespace Senswave.Users.Application.Users.DeleteAccount;

public class DeleteAccountValidator : AbstractValidator<DeleteAccountCommand>
{
    public DeleteAccountValidator()
    {
        RuleFor(x => x.Reason)
            .MaximumLength(512);
    }
}
