using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Infrastructure;

namespace Senswave.Devices.Application.Devices.Features.GetDevices;

internal class GetDevicesHandler(DevicesContext context) : IQueryHandler<GetDevicesQuery, List<Device>>
{
    public async Task<IResult<List<Device>>> Handle(GetDevicesQuery request, CancellationToken cancellationToken)
    {
        var query = context.Devices
            .Where(x => x.OwnerId == request.UserId)
            .Include(x => x.StateOperation)
            .ThenInclude(x => x.OperationValues)
            .OrderBy(x => x.View.Name)
            .Skip((request.Page - 1) * request.Size)
            .Take(request.Size)
            .AsNoTracking();

        var result = await query.ToListAsync(cancellationToken);

        if (result.Count == 0)
            return Result<List<Device>>.Failure([GetDevicesErrors.DevicesNotFound]);

        return Result<List<Device>>.Success(result);
    }
}
