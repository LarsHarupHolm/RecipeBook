using Microsoft.AspNetCore.DataProtection;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RecipeBook.LocalIntegrationSpike;
using System.Net;

const string DanishCulture = "da-DK";

var sqlPassword = Environment.GetEnvironmentVariable("MSSQL_SA_PASSWORD");
var azuriteAccounts = Environment.GetEnvironmentVariable("RECIPEBOOK_M101_AZURITE_ACCOUNTS");
if (string.IsNullOrEmpty(sqlPassword) || string.IsNullOrEmpty(azuriteAccounts)
  || !azuriteAccounts.StartsWith(LocalIntegration.AzuriteAccount + ":", StringComparison.Ordinal))
{
  Console.Error.WriteLine("Use Verify.ps1 to start the disposable services and supply their temporary credentials.");
  return 1;
}

try
{
  var sql = new SqlConnectionStringBuilder
  {
    DataSource = "127.0.0.1,1433",
    InitialCatalog = "RecipeBookM101",
    UserID = "sa",
    Password = sqlPassword,
    Encrypt = SqlConnectionEncryptOption.Mandatory,
    TrustServerCertificate = true,
  };

  var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Development });
  builder.Configuration.Sources.Clear();
  builder.Logging.ClearProviders();
  builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
  builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
  builder.Services.AddLocalization();
  builder.Services.Configure<RequestLocalizationOptions>(options => options
    .SetDefaultCulture(DanishCulture)
    .AddSupportedCultures(DanishCulture)
    .AddSupportedUICultures(DanishCulture));
  builder.Services.AddRazorComponents().AddInteractiveServerComponents();
  builder.Services.AddDbContextFactory<SmokeDbContext>(options => options.UseSqlServer(sql.ConnectionString,
    provider => provider.EnableRetryOnFailure()));
  builder.Services.AddSingleton(services => new LocalIntegration(
    services.GetRequiredService<IDbContextFactory<SmokeDbContext>>(), azuriteAccounts[(LocalIntegration.AzuriteAccount.Length + 1)..]));

  await using var app = builder.Build();
  app.UseRequestLocalization();
  app.UseAntiforgery();
  app.MapStaticAssets();
  app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

  await app.StartAsync();
  await BrowserSmoke.RunAsync(new Uri(app.Urls.Single()));
  return 0;
}
catch (Exception exception)
{
  // Provider and browser exception messages can contain request details.
  Console.Error.WriteLine($"Local integration verification failed ({exception.GetType().Name}).");
  return 1;
}
