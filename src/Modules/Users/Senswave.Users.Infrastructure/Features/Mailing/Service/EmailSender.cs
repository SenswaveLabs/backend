using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Senswave.Users.Infrastructure.Features.Mailing.Options;
using System.ComponentModel;
using System.Net;
using System.Net.Mail;

namespace Senswave.Users.Infrastructure.Features.Mailing.Service;

internal sealed class EmailSender : IEmailSender
{
    private readonly ILogger<EmailSender> _logger;
    private readonly EmailSenderOptions _options;
    private readonly SmtpClient? _smtpClient;

    public EmailSender(
        ILogger<EmailSender> logger, 
        IOptions<EmailSenderOptions> options)
    {
        _logger = logger;
        _options = options.Value ?? throw new InvalidDataException("Missing email sender options.");

        if(!_options.Enabled)
        {
            _logger.LogWarning("Email sending is disabled.");
            return;
        }

        _smtpClient = new SmtpClient
        {
            Host = _options.Host,
            Port = _options.Port,
            TargetName = $"SMTPSVC/${_options.Host}",
            Credentials = new NetworkCredential(_options.User, _options.Password),
            EnableSsl = _options.UseSsl,
            Timeout = 60,
            DeliveryFormat = SmtpDeliveryFormat.International
        };
        _smtpClient.SendCompleted += SendCompleted;
    }

    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("Email sending is disabled. (Email: {email})", email);
            return Task.CompletedTask;
        }

        try
        {
            var mail = Message(email, subject, htmlMessage);
            _smtpClient?.SendAsync(mail, email);
            _logger.LogInformation("Sending account confirmation token. (Email: {email})", email);
        }
        catch (Exception ex)
        {
            _logger.LogError("Failed to send account confirmation token. (Email {email}) Exception: {ex}", email, ex);
        }

        return Task.CompletedTask;
    }

    private void SendCompleted(object sender, AsyncCompletedEventArgs e)
    {
        var email = e.UserState?.ToString() ?? string.Empty;

        if (e.Error != null)
        {
            _logger.LogError(e.Error, "Failed to send mail to {email} with {error}", email, e.Error);
        }
        else
        {
            _logger.LogInformation("Sended account confirmation token. (Email: {email})", email);
        }
    }

    private MailMessage Message(string email, string subject, string html)
    {
        MailMessage mail = new()
        {
            From = new MailAddress(_options.SenderEmail),
            Subject = subject,
            Body = html
        };
        mail.To.Add(email);
        return mail;
    }
}
