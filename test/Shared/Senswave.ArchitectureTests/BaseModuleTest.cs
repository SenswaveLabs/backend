using Senswave.Abstractions.Commands;
using Senswave.Abstractions.Resulting;
using Senswave.Infrastructure;
using Senswave.Integration.DataTransfer.MessageReceivedFromDevice;
using System.Reflection;

namespace Senswave.ArchitectureTests;

public abstract class BaseModuleTest
{
    protected Assembly Infrastructure = typeof(InfrastructureModule).Assembly;
    protected Assembly Presentation = typeof(Api.Program).Assembly;

    /// <summary>
    /// Types that publish or send messages. Consumers may still use a DbContext and reply to a
    /// request with ConsumeContext.RespondAsync.
    /// </summary>
    protected static readonly string[] PublishingTypes =
    [
        "Senswave.Abstractions.Messaging.Interfaces.IPublishMessageBus",
        "Senswave.Abstractions.Messaging.Interfaces.IMessageBus",
        "MassTransit.IPublishEndpoint",
        "MassTransit.ISendEndpointProvider",
        "MassTransit.IBus",
        "Microsoft.AspNetCore.SignalR.IHubContext",
    ];

    /// <summary>
    /// Outside systems that Application services must not use directly: the database, MQTT and
    /// everything that publishes or sends messages. Asking another module with IRequestClient is
    /// still allowed until issue #277 is done.
    /// </summary>
    protected static readonly string[] OutsideSystemTypes =
    [
        "Microsoft.EntityFrameworkCore",
        "MQTTnet",
        .. PublishingTypes,
    ];

    protected static Assembly[] SharedAssemblies =>
        [
            typeof(ICommand).Assembly,
            typeof(InfrastructureModule).Assembly,
            typeof(MessageReceivedFromDeviceEvent).Assembly,
            typeof(Result).Assembly,
        ];

    protected static Assembly[] GetSenswaveAssemblies()
    {
        var names = Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory, "*.dll")
                .Where(f => Path.GetFileName(f).Contains("Senswave"))
                .ToArray();

        return names.Select(Assembly.LoadFrom).ToArray();
    }

    protected static Assembly[] GetDomainAssemblies() => GetSenswaveAssemblies()
        .Where(a => a.FullName!.Contains("Domain"))
        .ToArray();

    protected static Assembly[] GetApplicationAssemblies() => GetSenswaveAssemblies()
        .Where(a => a.FullName!.Contains("Application"))
        .ToArray();

    protected Assembly[] GetInfrastructureAssemblies() => GetSenswaveAssemblies()
        .Where(a => a.FullName!.Contains("Infrastructure") && a.FullName != Infrastructure.FullName)
        .ToArray();

    protected Assembly[] GetApiAssemblies() => GetSenswaveAssemblies()
        .Where(a => a.FullName!.Contains("Api") && a.FullName != Presentation.FullName)
        .ToArray();
}
