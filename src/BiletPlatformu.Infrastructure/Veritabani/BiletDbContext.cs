using BiletPlatformu.Domain.Etkinlikler;
using Microsoft.EntityFrameworkCore;

namespace BiletPlatformu.Infrastructure.Veritabani;

public class BiletDbContext(DbContextOptions<BiletDbContext> secenekler) : DbContext(secenekler)
{
    public DbSet<Etkinlik> Etkinlikler => Set<Etkinlik>();

    protected override void OnModelCreating(ModelBuilder model) =>
        model.ApplyConfigurationsFromAssembly(typeof(BiletDbContext).Assembly);
}
