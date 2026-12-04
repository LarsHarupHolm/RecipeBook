using System.Reflection;
using Xunit;

namespace RecipeBook.Domain.Tests;

public sealed class ProjectSmokeTests
{
  [Fact]
  public void Load_ReferencedProject_ResolvesAssembly()
  {
    // Arrange
    const string ExpectedAssemblyName = "RecipeBook.Domain";

    // Act
    var assembly = Assembly.Load(ExpectedAssemblyName);

    // Assert
    Assert.Equal(ExpectedAssemblyName, assembly.GetName().Name);
  }
}
