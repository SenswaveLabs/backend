using Senswave.Devices.Domain.Devices;

namespace Senswave.Devices.Application.Devices.Features.GetDeviceIcons;

public class GetDeviceIconsHandler : IQueryHandler<GetDeviceIconsQuery, IReadOnlyList<string>>
{
    public Task<Result<IReadOnlyList<string>>> Handle(GetDeviceIconsQuery request, CancellationToken cancellationToken)
        => Task.FromResult(Result<IReadOnlyList<string>>.Success(DeviceIconCatalog.Keys));
}
