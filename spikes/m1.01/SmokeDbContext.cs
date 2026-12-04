using Microsoft.EntityFrameworkCore;

namespace RecipeBook.LocalIntegrationSpike;

internal sealed class SmokeDbContext(DbContextOptions<SmokeDbContext> options) : DbContext(options)
{
  public DbSet<SmokeRow> SmokeRows => Set<SmokeRow>();
}

internal sealed record SmokeRow(Guid Id, string Marker);
