using Senswave.Devices.Domain.Operations.Entities;
using System.Text.Json;

namespace Senswave.Devices.Domain.Operations.Types.Integer;

public static class IntegerOperationExtenstions
{
    public static IntegerOperation AsIntegerOperation(this Operation operation)
    {
        var configuration = JsonSerializer
            .Deserialize<IntegerOperationConfiguration>(operation.Configuration)!;

        return new IntegerOperation(operation, configuration);
    }
}
