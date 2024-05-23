using MassTransit.Configuration;

namespace Senswave.Users.Infrastructure.Features.Mailing.Options;

public class EmailSenderOptions : IOptions
{
    public const string SectionName = "Smtp";

    public string Host { get; set; }
    public int Port { get; set; }
    public string Password { get; set; }
    public string User { get; set; }
    public string SenderEmail { get; set; }
    public bool UseSsl { get; set; }
    public bool Enabled { get; set; }
}
