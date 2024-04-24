using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;

namespace Senswave.Devices.Application.Devices.Features.GetDevices;

internal class GetDevicesHandler(IDevicesQueryRepository repository) : IQueryHandler<GetDevicesQuery, IList<Device>>
{
    public async Task<IResult<IList<Device>>> Handle(GetDevicesQuery request, CancellationToken cancellationToken)
    {
        var result = await repository
            .GetDevicesWithOperations(request.UserId, request.HomeId, request.Page, request.Size, cancellationToken);

        if (result.Count == 0)
            return Result<IList<Device>>.Failure([GetDevicesErrors.DevicesNotFound]);

        return Result<IList<Device>>.Success(result);
    }
}
