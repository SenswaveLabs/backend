using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Senswave.Abstractions.Cryptography;

namespace Senswave.Infrastructure.Web.Cryptography;

internal class SimplePasswordHasherService(
    IOptions<PasswordHasherOptions> options) : IPasswordHashingService
{
    private PasswordHasher<object> hasher = new(options);

    public string HashPassword(string password)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Password cannot be null or empty.", nameof(password));

        return hasher.HashPassword(null, password);
    }

    public bool VerifyPassword(string hashedPassword, string password)
    {
        if (string.IsNullOrEmpty(hashedPassword))
            return false;

        if (string.IsNullOrEmpty(password))
            return false;

        var result = hasher.VerifyHashedPassword(null, hashedPassword, password);

        return result == PasswordVerificationResult.Success || result == PasswordVerificationResult.SuccessRehashNeeded;
    }
}
