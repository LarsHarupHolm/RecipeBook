using System.Reflection;
using Xunit;

namespace RecipeBook.Infrastructure.IntegrationTests;

public sealed class ProjectSmokeIntegrationTests
{
  [Fact]
  public void Load_ReferencedProject_ResolvesAssembly()
  {
    var assembly = Assembly.Load("RecipeBook.Infrastructure");

    Assert.Equal("RecipeBook.Infrastructure", assembly.GetName().Name);
  }
}
