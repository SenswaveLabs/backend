using MassTransit.Configuration;

namespace Senswave.Users.Infrastructure.Features.Mailing.Options;

public class EmailSenderOptions : IOptions
{
    public const string SectionName = "Smtp";

    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string Password { get; set; } = string.Empty;
    public string User { get; set; } = string.Empty;
    public string SenderEmail { get; set; } = string.Empty;
    public bool UseSsl { get; set; }
    public bool Enabled { get; set; }
}
