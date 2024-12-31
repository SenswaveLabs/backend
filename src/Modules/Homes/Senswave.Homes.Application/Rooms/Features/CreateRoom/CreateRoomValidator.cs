using FluentValidation;

namespace Senswave.Homes.Application.Rooms.Features.CreateRoom;

public class CreateRoomValidator : AbstractValidator<CreateRoomCommand>
{
    public CreateRoomValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.HomeId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .Length(3, 64);
    }
}
