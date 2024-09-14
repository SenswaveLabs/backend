using FluentValidation;

namespace Senswave.Homes.Application.Homes.Features.PatchRoom;

public class PatchRoomValidator : AbstractValidator<PatchRoomCommand>
{
    public PatchRoomValidator()
    {
        RuleFor(x => x.Name)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.Name))
            .Length(3, 64)
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.RoomId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
