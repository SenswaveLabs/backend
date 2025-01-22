using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Operations.Types.Integer;

public class IntegerOperation(
    Operation operation,
    IntegerOperationConfiguration configuration) : BaseOperation(configuration)
{
    public override Result<OperationAssembledModel> Assemble(JsonNode value)
    {
        throw new NotImplementedException();
    }

    public override Result<OperationValue> Process(string payload)
    {
        throw new NotImplementedException();
    }

    public override JsonObject ToConfiguration()
    {
        throw new NotImplementedException();
    }

    public override Task<Result> Validate()
    {
        throw new NotImplementedException();
    }
}
