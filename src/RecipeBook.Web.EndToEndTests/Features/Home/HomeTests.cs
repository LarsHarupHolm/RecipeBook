using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Playwright;
using RecipeBook.Web.Components;
using Xunit;

namespace RecipeBook.Web.EndToEndTests.Features.Home;

public sealed class HomeTests
{
  [Fact]
  public async Task OpenHome_DevelopmentHost_RendersDanishStartupPageAsync()
  {
    // Arrange
    await using var factory = new WebApplicationFactory<App>();
    await using var host = factory.WithWebHostBuilder(builder => builder
      .UseEnvironment(Environments.Development)
      .ConfigureAppConfiguration((_, configuration) => configuration
        .AddInMemoryCollection(new Dictionary<string, string?> { ["ProductName"] = null }))
      .ConfigureServices(services => services.AddDataProtection().UseEphemeralDataProtectionProvider()));
    host.UseKestrel(0);
    using var client = host.CreateClient();
    var address = client.BaseAddress ?? throw new InvalidOperationException("The test host did not report its address.");

    using var playwright = await Playwright.CreateAsync();
    await using var browser = await playwright.Chromium.LaunchAsync();
    var page = await browser.NewPageAsync();

    // Act
    var response = await page.GotoAsync(address.AbsoluteUri);

    // Assert
    Assert.NotNull(response);
    Assert.True(response.Ok);
    await Assertions.Expect(page.Locator("html")).ToHaveAttributeAsync("lang", "da-DK");
    var heading = page.GetByRole(AriaRole.Main).GetByRole(AriaRole.Heading, new()
    {
      Level = 1,
    });
    await Assertions.Expect(heading).ToHaveTextAsync("Opskriften");
    await Assertions.Expect(page).ToHaveTitleAsync("Opskriften");
  }
}
