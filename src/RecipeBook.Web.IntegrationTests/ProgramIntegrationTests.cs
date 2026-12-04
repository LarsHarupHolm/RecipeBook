using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RecipeBook.Web.Components;
using System.Net;
using Xunit;

namespace RecipeBook.Web.IntegrationTests;

public sealed class ProgramIntegrationTests
{
  [Theory]
  [InlineData(true, HttpStatusCode.OK)]
  [InlineData(false, HttpStatusCode.NotFound)]
  public async Task GetHome_ApplicationEnvironment_ReturnsExpectedStatusAsync(bool isDevelopment, HttpStatusCode expectedStatus)
  {
    // Arrange
    var environment = isDevelopment ? Environments.Development : Environments.Production;
    await using var factory = new WebApplicationFactory<App>();
    await using var host = factory.WithWebHostBuilder(builder => builder
      .UseEnvironment(environment)
      .ConfigureServices(services => services.AddDataProtection().UseEphemeralDataProtectionProvider()));
    using var client = host.CreateClient();

    // Act
    using var response = await client.GetAsync("/", TestContext.Current.CancellationToken);

    // Assert
    Assert.Equal(expectedStatus, response.StatusCode);
  }
}
