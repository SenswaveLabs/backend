using Microsoft.AspNetCore.Http;
using Senswave.Abstractions.Resulting;

namespace Senswave.Shared.Resulting;

public class Error(int statusCode, string code, string message) : IError
{
    public int StatusCode => statusCode;
    public string Code => code;
    public string Message => message;

    public static Error None 
        => new(200, string.Empty, string.Empty);

    public static Error NotFound(string code, string message)
        => new(StatusCodes.Status404NotFound, code, message);
    public static Error Validation(string code, string message)
        => new(StatusCodes.Status400BadRequest, code, message);
    public static Error Conflict(string code, string message)
        => new(StatusCodes.Status409Conflict, code, message);
    public static Error Failure(string code, string message)
        => new(StatusCodes.Status400BadRequest, code, message);
    public static Error ServerError(string code, string message)
        => new(StatusCodes.Status500InternalServerError, code, message);
}
