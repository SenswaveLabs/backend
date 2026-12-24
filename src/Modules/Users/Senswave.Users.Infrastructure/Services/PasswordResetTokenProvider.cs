using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Infrastructure.Options;

namespace Senswave.Users.Infrastructure.Services;

internal sealed class PasswordResetTokenProvider(
    IDataProtectionProvider dataProtectionProvider,
    IOptions<PasswordResetTokenOptions> options,
    ILogger<PasswordResetTokenProvider> logger)
    : DataProtectorTokenProvider<User>(dataProtectionProvider, options, logger);
