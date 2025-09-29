using Senswave.Users.Domain;

namespace Senswave.Users.Infrastructure.Options;

public class EmailSenderOptions
{
    public const string SectionName = $"{UsersOptions.SectionName}:Sender";

    public string ConfirmationDomain { get; set; } = string.Empty;

    public string ResetDomain { get; set; } = string.Empty;
}
