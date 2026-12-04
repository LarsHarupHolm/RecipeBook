using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace RecipeBook.LocalIntegrationSpike;

internal sealed class LocalIntegration(IDbContextFactory<SmokeDbContext> contexts, string blobKey)
{
  internal const string AzuriteAccount = "m101smoke";

  public async Task RunAsync(CancellationToken cancellationToken)
  {
    var id = Guid.CreateVersion7();
    var marker = $"synthetic-m101-{id:N}";

    Console.WriteLine("Checking SQL Server write and independent read.");
    await using (var write = await contexts.CreateDbContextAsync(cancellationToken))
    {
      await write.Database.EnsureCreatedAsync(cancellationToken);
      write.SmokeRows.Add(new SmokeRow(id, marker));
      await write.SaveChangesAsync(cancellationToken);
    }

    await using (var read = await contexts.CreateDbContextAsync(cancellationToken))
    {
      var storedMarker = await read.SmokeRows.AsNoTracking()
        .Where(row => row.Id == id)
        .Select(row => row.Marker)
        .SingleAsync(cancellationToken);
      if (storedMarker != marker)
      {
        throw new InvalidOperationException("The SQL value differed after readback.");
      }
    }

    Console.WriteLine("PASS SQL Server inserted and read back one synthetic row through separate EF Core contexts.");
    Console.WriteLine("Checking private Azurite upload, download and anonymous access.");
    var credentials = new StorageSharedKeyCredential(AzuriteAccount, blobKey);
    var service = new BlobServiceClient(new Uri($"http://127.0.0.1:10000/{AzuriteAccount}"), credentials,
      new BlobClientOptions(BlobClientOptions.ServiceVersion.V2025_11_05));
    var container = service.GetBlobContainerClient($"m101-{id:N}");
    await container.CreateAsync(PublicAccessType.None, cancellationToken: cancellationToken);
    var policy = await container.GetAccessPolicyAsync(cancellationToken: cancellationToken);
    if (policy.Value.BlobPublicAccess != PublicAccessType.None)
    {
      throw new InvalidOperationException("Azurite did not report private access for the container.");
    }

    var blob = container.GetBlobClient("synthetic.txt");
    var payload = BinaryData.FromString(marker);
    await blob.UploadAsync(payload, cancellationToken: cancellationToken);
    var download = await blob.DownloadContentAsync(cancellationToken);
    if (!download.Value.Content.ToMemory().Span.SequenceEqual(payload.ToMemory().Span))
    {
      throw new InvalidOperationException("The downloaded blob bytes differed after readback.");
    }

    Console.WriteLine("PASS Azure Blob SDK uploaded and downloaded identical bytes from a private Azurite container.");
    using var anonymous = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseProxy = false });
    using var response = await anonymous.GetAsync(blob.Uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
    var errorCode = response.Headers.TryGetValues("x-ms-error-code", out var codes) ? codes.Single() : null;
    Console.WriteLine($"Anonymous GET of the same blob returned HTTP {(int)response.StatusCode} ({errorCode ?? "no storage error code"}).");
    if (response.StatusCode != HttpStatusCode.Forbidden)
    {
      throw new InvalidOperationException("Azurite did not reject the anonymous blob read as forbidden.");
    }
  }
}
