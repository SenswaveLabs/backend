namespace Senswave.Users.Application.Users.AcceptConditions;

public class CreateConsentsCommand : ICommand
{
    public Guid UserId { get; set; }
}
