using Senswave.Abstractions.Commands;

namespace Senswave.Homes.Application.Homes.Features.DeleteHome;

public class DeleteHomeCommand: ICommand
{
    public string UserId { get; set; } = string.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;
}