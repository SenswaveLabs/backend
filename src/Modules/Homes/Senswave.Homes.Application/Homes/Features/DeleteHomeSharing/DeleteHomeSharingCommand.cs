using Senswave.Abstractions.Commands;

namespace Senswave.Homes.Application.Homes.Features.DeleteHomeSharing;

public class DeleteHomeSharingCommand : ICommand<Guid>
{
    public Guid HomeSharingId { get; set; } = Guid.Empty;
    
    public Guid UserId { get; set; } = Guid.Empty;
    
}