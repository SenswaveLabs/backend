using Senswave.Abstractions.Resulting;
using Senswave.Shared.Resulting;

namespace Senswave.Shared.Extensions;

public static class ErrorExtensions
{
    public static Error[] ToArray(this Error error, IError[] errors)
    {
        if (errors.Length == 0)
            return [error];

        var errorList = new List<Error>(errors.Length + 1)
        {
            error
        };

        errorList.AddRange(errors.Select(x => (Error)x));

        return errorList.ToArray();
    }

    public static Error[] ToArray(this IError[] errors)
    {
        var errorList = new List<Error>(errors.Length);

        errorList.AddRange(errors.Select(x => (Error)x));

        return errorList.ToArray();
    }
}
