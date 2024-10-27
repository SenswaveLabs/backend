using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Exceptions;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Operations.Types;
using Senswave.Devices.Domain.Operations.Types.Boolean;
using Senswave.Devices.Domain.Operations.Types.Integer;
using Senswave.Devices.Domain.Operations.Types.Number;
using Senswave.Devices.Domain.Operations.Types.Text;
using System.Text.Json;

namespace Senswave.Devices.Application.Operations.Services;

public class OperationMessageProcessor(ILogger<OperationMessageProcessor> logger) : IOperationMessageProcessor
{
    private static readonly Error InvalidOperationType = Error.NotFound("OperationTypeNotFound");

    public IResult<string> ProcessMessage(Operation entity, string payload)
    {
        try
        {
            return entity.OperationType switch
            {
                OperationType.TextValue => ProcessMessage<TextOperation>(entity, payload),
                OperationType.BooleanValue => ProcessMessage<BooleanOperation>(entity, payload),
                OperationType.NumberValue => ProcessMessage<NumberOperation>(entity, payload),
                OperationType.IntegerValue => ProcessMessage<IntegerOperation>(entity, payload),
                _ => Result<string>.Failure([InvalidOperationType]),
            };
        }
        catch (FailedToReadFieldException ex)
        {
            logger.LogError("Failed to interprete operation {operation}: {message}", entity, ex.Message);
            return Result<string>.Failure([]);
        }
        catch (InvalidCastException ex)
        {
            logger.LogError("Failed to interprete operation {operation}: {message}", entity, ex.Message);
            return Result<string>.Failure([]);
        }
        catch (FormatException ex)
        {
            logger.LogError("Failed to interprete boolean operation {operation}: {message}", entity, ex.Message);
            return Result<string>.Failure([]);
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to interprete boolean operation {operation}: {message}", entity, ex.Message);
            return Result<string>.Failure([]);
        }
    }

    private static IResult<string> ProcessMessage<T>(Operation entity, string payload) where T : IOperation
    {
        var operation = JsonSerializer.Deserialize<T>(entity.OperationConfiguration);
        return operation!.ProcessMessage(payload);
    }
}
