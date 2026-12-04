using Microsoft.Playwright;

namespace RecipeBook.LocalIntegrationSpike;

internal static class BrowserSmoke
{
  public static async Task RunAsync(Uri address)
  {
    using var playwright = await Playwright.CreateAsync();
    await using var browser = await playwright.Chromium.LaunchAsync();
    await VerifyInteractionAsync(browser, address, mobile: false);
    await VerifyInteractionAsync(browser, address, mobile: true);
  }

  private static async Task VerifyInteractionAsync(IBrowser browser, Uri address, bool mobile)
  {
    // Arrange
    var scenario = mobile ? "mobile dark touch" : "desktop light keyboard";
    Console.WriteLine($"Checking Chromium {scenario} interaction.");
    await using var context = await browser.NewContextAsync(new()
    {
      ColorScheme = mobile ? ColorScheme.Dark : ColorScheme.Light,
      ViewportSize = mobile
        ? new()
        {
          Width = 390,
          Height = 844,
        }
        : new()
        {
          Width = 1280,
          Height = 800,
        },
      HasTouch = mobile,
      IsMobile = mobile,
    });
    var page = await context.NewPageAsync();
    var circuit = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    page.WebSocket += (_, socket) =>
    {
      if (new Uri(socket.Url).AbsolutePath == "/_blazor")
      {
        circuit.TrySetResult();
      }
    };

    var navigation = await page.GotoAsync(address.AbsoluteUri);
    if (navigation?.Ok is not true)
    {
      throw new InvalidOperationException("The spike did not return a successful navigation response.");
    }

    await circuit.Task.WaitAsync(TimeSpan.FromSeconds(10));
    await Assertions.Expect(page.Locator("html")).ToHaveAttributeAsync("lang", "da-DK");
    await Assertions.Expect(page).ToHaveTitleAsync("Lokal integrationstest");
    var button = page.GetByRole(AriaRole.Button, new()
    {
      Name = "Kør testen",
      Exact = true,
    });
    var status = page.GetByRole(AriaRole.Status);
    await Assertions.Expect(status).ToHaveTextAsync("Klar til at teste.");

    // Act
    if (mobile)
    {
      await button.TapAsync();
    }
    else
    {
      await page.Keyboard.PressAsync("Tab");
      await Assertions.Expect(button).ToBeFocusedAsync();
      await page.Keyboard.PressAsync("Enter");
    }

    // Assert
    await page.WaitForFunctionAsync("""
      () => ['Passed', 'Failed'].includes(document.querySelector('[role=status]')?.dataset.result)
      """, options: new()
    {
      Timeout = 35_000,
    });
    await Assertions.Expect(status).ToHaveTextAsync("Testen er bestået.");
    if (!await page.EvaluateAsync<bool>("() => document.documentElement.scrollWidth <= window.innerWidth"))
    {
      throw new InvalidOperationException("The smoke page overflowed the viewport horizontally.");
    }

    Console.WriteLine($"PASS Chromium {scenario} confirmed the server-rendered result via the Blazor WebSocket circuit.");
  }
}
