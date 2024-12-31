using Senswave.Devices.Domain.Widgets.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Senswave.Devices.Api.Widgets.Shared.Position;

internal static class PositionExtensions
{
    public static WidgetPosition ToWidgetPosition(this PositionDto dto) => new()
    {
        X = dto.X,
        Y = dto.Y,
        Width = dto.Width,
        Height = dto.Height
    };
}
