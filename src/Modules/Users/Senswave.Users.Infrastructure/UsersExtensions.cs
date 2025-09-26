
using MassTransit.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Repositories;
using Senswave.Users.Infrastructure.Consumers;
using Senswave.Users.Infrastructure.Features.Mailing.Options;
using Senswave.Users.Infrastructure.Features.Mailing.Service;
using Senswave.Users.Infrastructure.Repositories;

namespace Senswave.Users.Infrastructure;

public static class UsersExtensions
{
    public static void AddUsersInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<UsersContext>();

        services.AddIdentity<User, IdentityRole<Guid>>()
            .AddEntityFrameworkStores<UsersContext>()
            .AddApiEndpoints()
            .AddDefaultTokenProviders();

        services.AddSingleton<IEmailSender<User>, HtmlEmailSender>();

        services.Configure<EmailSenderOptions>(configuration.GetSection(EmailSenderOptions.SectionName));

        services.AddScoped<ICommandUserRepository, CommandUserRepository>();
        services.AddScoped<IQueryUserRepository, QueryUserRepository>();

        services.RegisterConsumer<UserByEmailConsumer>();
        services.RegisterConsumer<UsersEmailsConsumer>();
    }
}
