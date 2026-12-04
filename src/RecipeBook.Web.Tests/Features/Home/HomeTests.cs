using AutoFixture;
using Bunit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using HomeComponent = RecipeBook.Web.Features.Home.Home;

namespace RecipeBook.Web.Tests.Features.Home;

public sealed class HomeTests
{
  [Fact]
  public async Task Render_ConfiguredProductName_DisplaysNameInMainHeadingAsync()
  {
    // Arrange
    var fixture = new Fixture();
    var productName = fixture.Create<string>();
    var configuration = new ConfigurationBuilder()
      .AddInMemoryCollection(new Dictionary<string, string?> { ["ProductName"] = productName })
      .Build();

    await using var context = new BunitContext();
    context.Services.AddSingleton<IConfiguration>(configuration);
    context.Services.AddLocalization(options => options.ResourcesPath = "Resources");

    // Act
    var home = context.Render<HomeComponent>();

    // Assert
    Assert.Equal(productName, home.Find("main h1").TextContent);
  }
}
