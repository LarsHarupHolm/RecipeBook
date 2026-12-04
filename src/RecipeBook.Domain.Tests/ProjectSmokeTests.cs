using System.Reflection;
using Xunit;

namespace RecipeBook.Domain.Tests;

public sealed class ProjectSmokeTests
{
  [Fact]
  public void Load_ReferencedProject_ResolvesAssembly()
  {
    var assembly = Assembly.Load("RecipeBook.Domain");

    Assert.Equal("RecipeBook.Domain", assembly.GetName().Name);
  }
}
