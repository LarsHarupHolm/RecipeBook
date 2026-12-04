using System.Reflection;
using Xunit;

namespace RecipeBook.Application.Tests;

public sealed class ProjectSmokeTests
{
  [Fact]
  public void Load_ReferencedProject_ResolvesAssembly()
  {
    // Arrange
    const string ExpectedAssemblyName = "RecipeBook.Application";

    // Act
    var assembly = Assembly.Load(ExpectedAssemblyName);

    // Assert
    Assert.Equal(ExpectedAssemblyName, assembly.GetName().Name);
  }
}
