using System.Reflection;

namespace Senswave.ArchitectureTests.Modules;

[Trait("Collection", "ArchitectureTests")]
public class InfrastructureTests : BaseModuleTest
{
    [Fact]
    public void CanHaveDependencyOnDomainAndApplication()
    {
        //Arrange
        var domain = GetDomainAssemblies();
        var application = GetApplicationAssemblies();
        var infrastructure = GetInfrastructureAssemblies();
        var excluded = SharedAssemblies;

        //Act

        var invalidRefs = new Dictionary<Assembly, List<AssemblyName>>();

        foreach (var infrastructureAssembly in infrastructure)
        {
            var referencedAssemblies = infrastructureAssembly
                .GetReferencedAssemblies();

            var invalidReferences = referencedAssemblies
                .Where(x => x.FullName.Contains("Senswave"))
                .Where(x => !excluded.Any(y => y.GetName().Name == x.Name))
                .Where(x => !domain.Any(y => y.GetName().Name == x.Name))
                .Where(x => !application.Any(y => y.GetName().Name == x.Name))
                .ToList();

            invalidRefs.Add(infrastructureAssembly, invalidReferences);
        }

        //Assert

        Assert.NotEmpty(invalidRefs);

        foreach (var invalidRef in invalidRefs)
        {
            Assert.Empty(invalidRef.Value);
        }
    }
}
