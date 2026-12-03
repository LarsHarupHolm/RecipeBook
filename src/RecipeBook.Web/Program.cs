using RecipeBook.Web.Components;

const string DanishCulture = "da-DK";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.Configure<RequestLocalizationOptions>(options => options
  .SetDefaultCulture(DanishCulture)
  .AddSupportedCultures(DanishCulture)
  .AddSupportedUICultures(DanishCulture));
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  // The startup page has no authentication and is available only in Development.
  app.UseRequestLocalization();
  app.UseAntiforgery();
  app.MapStaticAssets();
  app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
}

app.Run();
