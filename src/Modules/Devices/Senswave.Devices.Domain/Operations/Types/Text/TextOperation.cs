using Newtonsoft.Json.Linq;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Models;
using System.Globalization;

namespace Senswave.Devices.Domain.Operations.Types.Text;

public class TextOperation : BaseOperation
{
    private static readonly Error InvalidPayload = Error.Failure("PayloadIsTooLong");

    private const int MaxPayloadLength = 2048;

    public override Result<OperationAssembledModel> AssembleMessage(string value)
    {
        if (!IsJson)
            return Result<OperationAssembledModel>.Success(new OperationAssembledModel { Payload = value, Value = value.ToString(CultureInfo.InvariantCulture) });

        var payload = PrepareJsonPayload(value);

        return Result<OperationAssembledModel>.Success(new OperationAssembledModel { Payload = payload, Value = value.ToString(CultureInfo.InvariantCulture) });
    }

    public override Result<string> ProcessMessage(string payload)
    {
        if (payload.Length > MaxPayloadLength)
            return Result<string>.Failure([InvalidPayload]);

        if (!IsJson) 
            return Result<string>.Success(payload);

        var message = ReadJsonField(payload);

        if (message.Type != JTokenType.String)
            return Result<string>.Failure([InvalidDataType]);

        return Result<string>.Success(message.Value<string>()!);
    }
}
