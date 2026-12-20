using Microsoft.EntityFrameworkCore;
using NetArchTest.Rules;
using System.Reflection;

namespace Senswave.ArchitectureTests.Modules;

/// <summary>
/// Code that saves data must not publish messages. Events are published by the caller
/// (a handler, consumer or application service) only after the save has succeeded, so a
/// message never describes a change that was not stored. Losing an event after a successful
/// save is accepted; announcing a change that was rolled back is not.
/// </summary>
[Trait("Collection", "ArchitectureTests")]
public class PersistenceTests : BaseModuleTest
{
    private static readonly string[] MessagingNamespaces =
    [
        "Senswave.Abstractions.Messaging",
        "MassTransit",
        "Microsoft.AspNetCore.SignalR",
    ];

    // Types that publish or send messages. Consumers may still use the DbContext and reply to a
    // request with ConsumeContext.RespondAsync.
    private static readonly string[] PublishingTypes =
    [
        "Senswave.Abstractions.Messaging.Interfaces.IPublishMessageBus",
        "Senswave.Abstractions.Messaging.Interfaces.IMessageBus",
        "MassTransit.IPublishEndpoint",
        "MassTransit.ISendEndpointProvider",
        "MassTransit.IBus",
        "Microsoft.AspNetCore.SignalR.IHubContext",
    ];

    [Fact]
    public void RepositoriesDoNotPublishMessages()
    {
        // Arrange
        var assemblies = GetModuleAssemblies();

        // Act
        var result = Types.InAssemblies(assemblies)
            .That()
            .HaveNameEndingWith("Repository")
            .Should()
            .NotHaveDependencyOnAny(MessagingNamespaces)
            .GetResult();

        // Assert
        Assert.NotEmpty(assemblies);
        Assert.True(result.IsSuccessful, FailureMessage(result));
    }

    [Fact]
    public void TypesThatUseDbContextDoNotPublishMessages()
    {
        // Arrange
        var assemblies = GetModuleAssemblies();
        var contexts = assemblies
            .SelectMany(GetLoadableTypes)
            .Where(type => type.IsClass && typeof(DbContext).IsAssignableFrom(type))
            .Select(type => type.FullName!)
            .ToArray();

        // Act
        var result = Types.InAssemblies(assemblies)
            .That()
            .HaveDependencyOnAny(contexts)
            .Should()
            .NotHaveDependencyOnAny(PublishingTypes)
            .GetResult();

        // Assert
        Assert.NotEmpty(contexts);
        Assert.True(result.IsSuccessful, FailureMessage(result));
    }

    private static Assembly[] GetModuleAssemblies() => GetSenswaveAssemblies()
        .Where(assembly => assembly.GetName().Name!.StartsWith("Senswave.", StringComparison.Ordinal))
        .Where(assembly => !assembly.GetName().Name!.Contains("Tests", StringComparison.Ordinal))
        .ToArray();

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types.OfType<Type>();
        }
    }

    private static string FailureMessage(TestResult result) =>
        "These types save data and publish messages. Return what changed and publish from the caller "
        + "after the save succeeds: " + string.Join(", ", result.FailingTypeNames ?? []);
}
