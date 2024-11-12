using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Operations.Types;
using Senswave.Devices.Domain.Operations.Types.Boolean;
using Senswave.Devices.Domain.Operations.Types.Integer;
using Senswave.Devices.Domain.Operations.Types.Number;
using Senswave.Devices.Domain.Operations.Types.Text;
using System.Text.Json;

namespace Senswave.Devices.Application.Operations.Services;

public class OperationMessageAssembler(ILogger<OperationMessageAssembler> logger) : IOperationMessageAssembler
{
    private static Error InvalidOperationType = Error.NotFound("OperationTypeNotFound");
    private static Error FailedToProcess = Error.Failure("FailedToProcessConfiguration");
    private static Error Fail = Error.NotFound("UnexpectedFailPreparingMessage");

    public IResult<object> AssembleMessage(Operation entity, string value)
    {
        try
        {
            return entity.OperationType switch
            {
                OperationType.TextValue => AssembleMessage<TextOperation>(entity, value),
                OperationType.BooleanValue => AssembleMessage<BooleanOperation>(entity, value),
                OperationType.NumberValue => AssembleMessage<NumberOperation>(entity, value),
                OperationType.IntegerValue => AssembleMessage<IntegerOperation>(entity, value),
                _ => Result<object>.Failure([InvalidOperationType]),
            };
        }
        catch (JsonException)
        {
            logger.LogError("Failed to parse configuration");
            return Result<object>.Failure([FailedToProcess]);
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to prepare message for operation {operation}: {message}", entity, ex.Message);
            return Result<object>.Failure([Fail]);
        }
    }

    private static IResult<object> AssembleMessage<T>(Operation entity, string value) where T : IOperation
    {
        var operation = JsonSerializer.Deserialize<T>(entity.OperationConfiguration);
        return operation!.AssembleMessage(value);
    }
}
