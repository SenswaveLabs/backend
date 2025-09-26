using Microsoft.AspNetCore.Identity;
using RazorLight;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Interfaces;
using Senswave.Users.Infrastructure.Model;

namespace Senswave.Users.Infrastructure.Services;
internal class HtmlEmailSender(
    IEmailService emailService, 
    ILogger<HtmlEmailSender> logger) : IEmailSender<User>
{
    const string confirmationSubject = "Confirm your email";

    const string recoverySubject = "Password recovery";

    public async Task SendConfirmationLinkAsync(User user, string email, string confirmationLink)
    {
        logger.LogInformation("[User: {user}] Sending confirmation link.", user.Id);

        var engine = GetEngine();

        var model = new EmailLayoutModel()
        {
            Title = confirmationSubject,
            Content= $"Please confirm your email by clicking <a href='{confirmationLink}'>here</a>."
        };

        var content = await engine.CompileRenderAsync("View/Layout.cshtml", model);

        await emailService.SendEmailAsync(email, confirmationSubject, content);
    }

    public async Task SendPasswordResetCodeAsync(User user, string email, string resetCode)
    {
        logger.LogInformation("[User: {user}] Sending password reset code.", user.Id);

        throw new NotImplementedException();
    }

    public async Task SendPasswordResetLinkAsync(User user, string email, string resetLink)
    {
        logger.LogInformation("[User: {user}] Sending password reset link.", user.Id);

        throw new NotImplementedException();
    }

    public RazorLightEngine GetEngine() => new RazorLightEngineBuilder()
        .UseFileSystemProject(Directory.GetCurrentDirectory())
        .SetOperatingAssembly(typeof(HtmlEmailSender).Assembly)
        .UseMemoryCachingProvider()
        .Build();
}
