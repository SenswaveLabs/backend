using Senswave.Devices.Domain.Operations.Entities;
using System.Text.Json;

namespace Senswave.Devices.Domain.Operations.Types.Number;

public static class NumberOperationExtensions
{
    public static NumberOperation AsNumberOperation(this Operation operation)
    {
        var configuration = JsonSerializer
            .Deserialize<NumberOperationConfiguration>(operation.Configuration)!;

        return new NumberOperation(operation, configuration);
    }
}
