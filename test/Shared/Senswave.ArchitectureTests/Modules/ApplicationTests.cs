using NetArchTest.Rules;
using Senswave.Abstractions.Commands;
using Senswave.Abstractions.Queries;
using System.Reflection;

namespace Senswave.ArchitectureTests.Modules;

[Trait("Collection", "ArchitectureTests")]
public class ApplicationTests : BaseModuleTest
{
    [Fact]
    public void ApplicationCanHaveDepenedencyOnlyOnDomain()
    {
        //Arrange
        var application = GetApplicationAssemblies();
        var domain = GetDomainAssemblies();
        var excluded = SharedAssemblies;

        //Act

        var invalidRefs = new Dictionary<Assembly, List<AssemblyName>>();

        foreach (var applicationAssembly in application)
        {
            var referencedAssemblies = applicationAssembly
                .GetReferencedAssemblies();

            var invalidReferences = referencedAssemblies
                .Where(x => x.FullName.Contains("Senswave"))
                .Where(x => !x.FullName.Contains("Senswave.Shared"))
                .Where(x => !excluded.Any(y => y.GetName().Name == x.Name))
                .Where(x => !domain.Any(y => y.GetName().Name == x.Name))
                .ToList();

            invalidRefs.Add(applicationAssembly, invalidReferences);
        }

        //Assert

        Assert.NotEmpty(invalidRefs);

        foreach (var invalidRef in invalidRefs)
        {
            Assert.Empty(invalidRef.Value);
        }
    }

    /// <summary>
    /// Services in Application hold the business logic and use only interfaces. A class that talks
    /// to the database, the message bus or MQTT belongs in Infrastructure, behind an interface in
    /// Domain. Services may still ask other modules with IRequestClient. Handlers may also publish
    /// events after a successful save.
    /// </summary>
    [Fact]
    public void ApplicationServicesDoNotUseOutsideSystems()
    {
        // Arrange
        var application = GetApplicationAssemblies();

        // Act
        var result = Types.InAssemblies(application)
            .That()
            .AreClasses()
            .And()
            .DoNotHaveNameEndingWith("Handler")
            .Should()
            .NotHaveDependencyOnAny(OutsideSystemTypes)
            .GetResult();

        // Assert
        Assert.NotEmpty(application);
        Assert.True(
            result.IsSuccessful,
            "Move these classes to Infrastructure and use them through an interface in Domain: "
            + string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void ApplicationDoesNotUseTheDatabase()
    {
        // Arrange
        var application = GetApplicationAssemblies();

        // Act
        var result = Types.InAssemblies(application)
            .Should()
            .NotHaveDependencyOn("Microsoft.EntityFrameworkCore")
            .GetResult();

        // Assert
        Assert.NotEmpty(application);
        Assert.True(
            result.IsSuccessful,
            "Use a repository from Domain instead of EF Core in: " + string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void AllQueryImplementIQuery()
    {
        //Arrange
        var application = GetApplicationAssemblies();
        var baseQuery = typeof(IQuery<object>);

        //Act

        var results = new List<ConditionList>();

        foreach (var assembly in application)
        {
            var conditions = Types.InAssembly(assembly)
                .That()
                .ImplementInterface(baseQuery)
                .Should()
                .HaveNameEndingWith("Query");

            results.Add(conditions);
        }

        //Assert

        Assert.NotEmpty(results);

        foreach (var result in results)
        {
            Assert.True(result.GetResult().IsSuccessful);
        }
    }

    [Fact]
    public void AllCommandImplementICommand()
    {
        //Arrange
        var application = GetApplicationAssemblies();
        var baseQuery = typeof(ICommand);

        //Act

        var results = new List<ConditionList>();

        foreach (var assembly in application)
        {
            var conditions = Types.InAssembly(assembly)
                .That()
                .ImplementInterface(baseQuery)
                .Should()
                .HaveNameEndingWith("Command");

            results.Add(conditions);
        }

        //Assert

        Assert.NotEmpty(results);

        foreach (var result in results)
        {
            var validation = result.GetResult();
            Assert.True(validation.IsSuccessful);
        }
    }
}
