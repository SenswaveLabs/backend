using Newtonsoft.Json.Linq;
using Senswave.Abstractions.Resulting;
using Senswave.Shared.Resulting;

namespace Senswave.Devices.Domain.Operations.Types.Text;

public class TextOperation : BaseOperation
{
    private static readonly Error InvalidPayload = Error.Failure("PayloadIsTooLong");

    private const int MaxPayloadLength = 2048;

    public override IResult<object> AssembleMessage(string value)
    {
        if (!IsJson)
            return Result<object>.Success(value);

        var payload = PrepareJsonPayload(value);

        return Result<object>.Success(payload);
    }

    public override IResult<string> ProcessMessage(string payload)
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
