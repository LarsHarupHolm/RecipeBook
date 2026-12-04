using System.Reflection;
using Xunit;

namespace RecipeBook.Infrastructure.IntegrationTests;

public sealed class ProjectSmokeIntegrationTests
{
  [Fact]
  public void Load_ReferencedProject_ResolvesAssembly()
  {
    // Arrange
    const string ExpectedAssemblyName = "RecipeBook.Infrastructure";

    // Act
    var assembly = Assembly.Load(ExpectedAssemblyName);

    // Assert
    Assert.Equal(ExpectedAssemblyName, assembly.GetName().Name);
  }
}
