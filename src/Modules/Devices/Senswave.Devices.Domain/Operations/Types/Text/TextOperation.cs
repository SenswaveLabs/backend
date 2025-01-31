using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Operations.Types.Text;

//public sealed class TextOperation(
//    Operation operation, 
//    TextOperationConfiguration configuration) : BaseOperation(operation, configuration)
//{
//    #region Errors

//    #endregion

//    public override Result<OperationAssembledModel> CreatePayload(JsonNode value)
//    {
//        throw new NotImplementedException();
//    }

//    public override Result<OperationValue> ProcessPayload(string payload)
//    {
//        throw new NotImplementedException();
//    }

//    public override Task<Result<JsonObject>> Validate()
//    {
//        throw new NotImplementedException();
//    }

//    #region Protected

//    #endregion
//}
