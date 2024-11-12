using System.Security.Cryptography;
using Senswave.Homes.Domain.ShareHomes.Entities;
using Senswave.Homes.Domain.ShareHomes.Services;

namespace Senswave.Homes.Application.ShareHomes.Services;

public class PasswordGeneratorService : IPasswordGeneratorService
{
    private const int PASSWORD_LENGTH = 8;
    private const int VALID_DAYS = 1;

    public string GeneratePassword()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        return new string(Enumerable.Repeat(chars, PASSWORD_LENGTH)
            .Select(s => s[RandomNumberGenerator.GetInt32(s.Length)]).ToArray());
    }

    public bool IsInvitationValid(HomeSharingInvitation? invitation)
    {
        return invitation != null && invitation.CreatedAtUtc.AddDays(VALID_DAYS) > DateTime.UtcNow;
    }
}