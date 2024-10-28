using FluentValidation;

namespace Senswave.Homes.Application.Rooms.Features.PostRoom;

public class PostRoomValidator : AbstractValidator<PostRoomCommand>
{
    public PostRoomValidator()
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
