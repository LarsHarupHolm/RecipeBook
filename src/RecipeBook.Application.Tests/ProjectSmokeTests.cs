using System.Reflection;
using Xunit;

namespace RecipeBook.Application.Tests;

public sealed class ProjectSmokeTests
{
  [Fact]
  public void Load_ReferencedProject_ResolvesAssembly()
  {
    var assembly = Assembly.Load("RecipeBook.Application");

    Assert.Equal("RecipeBook.Application", assembly.GetName().Name);
  }
}
