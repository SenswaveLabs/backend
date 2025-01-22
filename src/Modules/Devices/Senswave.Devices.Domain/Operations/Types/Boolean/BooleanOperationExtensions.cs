using Senswave.Devices.Domain.Operations.Entities;
using System.Text.Json;

namespace Senswave.Devices.Domain.Operations.Types.Boolean;

public static class BooleanOperationExtensions
{
    public static BooleanOperation AsBooleanOperation(this Operation operation)
    {
        var configuration = JsonSerializer
            .Deserialize<BooleanOperationConfiguration>(operation.Configuration)!;

        return new BooleanOperation(operation, configuration);
    }
}
