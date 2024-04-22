using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Homes.Application.Homes.Features.PostHome;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Shared.Resulting;

namespace Senswave.Homes.Application.Homes.Features.DeleteHome;

public class DeleteHomeCommandHandler(HomeContext context, ILogger<DeleteHomeCommandHandler> logger): ICommandHandler<DeleteHomeCommand>
{
    public async Task<IResult> Handle(DeleteHomeCommand request, CancellationToken cancellationToken)
    {
        var home = await context.Homes
            .Include(h => h.Location)
            .SingleOrDefaultAsync(h => h.OwnerId == request.UserId && h.Id == request.HomeId, cancellationToken);
            
        if (home == null)
        {
            return Result.Failure([DeleteHomeErrors.HomeNotFound]);
        }
        
        // Home exists
        // Remove Location if exists
        if (home.Location != null)
        {
            context.Locations.Remove(home.Location);
            logger.LogInformation("Location with id = {locationId} deleted from database", home.Location.Id);
        }

        context.Homes.Remove(home);
        
        await context.SaveChangesAsync();
        
        logger.LogInformation("Home with id = {homeId} deleted from database", home.Id);

        return Result.Success();
    }
}